using System;
using System.Collections.Generic;
using System.Linq;

using PhoneVR.Networking.Protocol;

namespace PhoneVR.ProtocolTests
{
    /// <summary>
    /// Self-contained protocol test runner. No test framework dependency so it
    /// runs offline against the same ProtocolV1.cs the Unity client and the
    /// Windows host both compile.
    ///
    /// Exit code 0 = every test passed, 1 = at least one failure.
    /// </summary>
    internal static class Program
    {
        private static int _passed;
        private static int _failed;
        private static readonly List<string> _failures = new List<string>();

        private static int Main()
        {
            Console.WriteLine("PhoneVR Protocol V1 test suite");
            Console.WriteLine("==============================");
            Console.WriteLine();

            Run("Header size is 48 bytes", HeaderSize);
            Run("Field offsets match the wire spec", FieldOffsets);
            Run("Serialize produces exactly header+payload bytes", SerializedLength);
            Run("Round-trip preserves every header field", RoundTripHeader);
            Run("Round-trip preserves sessionId and correlationId byte order", RoundTripGuids);
            Run("Round-trip preserves an empty payload", EmptyPayload);
            Run("Round-trip preserves a binary payload", BinaryPayload);
            Run("Round-trip preserves a maximum-size payload (65535)", MaxPayload);
            Run("Payload larger than uint16 is rejected", OversizedPayloadRejected);
            Run("Buffer shorter than the header is rejected", TruncatedHeaderRejected);
            Run("Declared payload longer than the buffer is rejected", TruncatedPayloadRejected);
            Run("Unknown protocol version is rejected", WrongVersionRejected);
            Run("Null buffer is rejected", NullBufferRejected);
            Run("TryDeserializeHeader is non-throwing on bad input", TryDeserializeHeaderSafe);
            Run("TryDeserializeHeader succeeds on valid input", TryDeserializeHeaderValid);
            Run("Integers are little-endian on the wire", LittleEndianOnWire);
            Run("Sequence numbers wrap without corrupting the frame", SequenceWrap);
            Run("Two frames split cleanly from one stream", SplitTwoFrames);
            Run("A partial trailing frame stops the split", SplitPartialFrame);
            Run("Frame with trailing bytes keeps only the declared payload", TrailingBytesIgnored);
            Run("Default correlationId serializes as Guid.Empty", DefaultCorrelation);

            Console.WriteLine();
            Console.WriteLine("------------------------------");
            Console.WriteLine($"Passed: {_passed}");
            Console.WriteLine($"Failed: {_failed}");

            if (_failed > 0)
            {
                Console.WriteLine();
                Console.WriteLine("FAILURES:");
                foreach (var f in _failures)
                {
                    Console.WriteLine($"  - {f}");
                }

                return 1;
            }

            Console.WriteLine();
            Console.WriteLine("ALL PROTOCOL TESTS PASSED");
            return 0;
        }

        private static void Run(string name, Action test)
        {
            try
            {
                test();
                _passed++;
                Console.WriteLine($"  PASS  {name}");
            }
            catch (Exception ex)
            {
                _failed++;
                _failures.Add($"{name}: {ex.Message}");
                Console.WriteLine($"  FAIL  {name}");
                Console.WriteLine($"        {ex.Message}");
            }
        }

        // ---------------------------------------------------------------- tests

        private static void HeaderSize()
        {
            Equal(48, ProtocolV1.HEADER_SIZE, "HEADER_SIZE");

            // Independent recomputation: 1+1+16+4+8+16+2
            int recomputed = 1 + 1 + 16 + 4 + 8 + 16 + 2;
            Equal(recomputed, ProtocolV1.HEADER_SIZE, "recomputed header size");
        }

        private static void FieldOffsets()
        {
            Equal(0, ProtocolV1.OFFSET_VERSION, "OFFSET_VERSION");
            Equal(1, ProtocolV1.OFFSET_TYPE, "OFFSET_TYPE");
            Equal(2, ProtocolV1.OFFSET_SESSION_ID, "OFFSET_SESSION_ID");
            Equal(18, ProtocolV1.OFFSET_SEQUENCE, "OFFSET_SEQUENCE");
            Equal(22, ProtocolV1.OFFSET_TIMESTAMP, "OFFSET_TIMESTAMP");
            Equal(30, ProtocolV1.OFFSET_CORRELATION_ID, "OFFSET_CORRELATION_ID");
            Equal(46, ProtocolV1.OFFSET_PAYLOAD_LENGTH, "OFFSET_PAYLOAD_LENGTH");

            // The length field must end exactly at the header boundary.
            Equal(ProtocolV1.HEADER_SIZE, ProtocolV1.OFFSET_PAYLOAD_LENGTH + 2,
                "payloadLength end");
        }

        private static void SerializedLength()
        {
            var session = Guid.NewGuid();
            var payload = new byte[] { 1, 2, 3, 4, 5 };

            var frame = MessageSerializer.Serialize(
                (byte)MessageType.PoseUpdate, session, 7u, 123456789u, payload);

            Equal(ProtocolV1.HEADER_SIZE + payload.Length, frame.Length, "frame length");
        }

        private static void RoundTripHeader()
        {
            var session = Guid.Parse("6f9619ff-8b86-d011-b42d-00c04fc964ff");
            var correlation = Guid.Parse("11111111-2222-3333-4444-555555555555");
            const uint sequence = 4294967290u;      // near uint.MaxValue
            const ulong timestamp = 18446744073709551000ul;
            var payload = new byte[] { 0xDE, 0xAD, 0xBE, 0xEF };

            var bytes = MessageSerializer.Serialize(
                (byte)MessageType.PanelTransform, session, sequence, timestamp, payload, correlation);

            var frame = MessageSerializer.Deserialize(bytes);
            var h = frame.Header;

            Equal((byte)1, h.protocolVersion, "protocolVersion");
            Equal((byte)MessageType.PanelTransform, h.messageType, "messageType");
            Equal(session, h.sessionId, "sessionId");
            Equal(sequence, h.sequenceNumber, "sequenceNumber");
            Equal(timestamp, h.senderTimestampMs, "senderTimestampMs");
            Equal(correlation, h.correlationId, "correlationId");
            Equal((ushort)payload.Length, h.payloadLength, "payloadLength");
            True(frame.Payload.SequenceEqual(payload), "payload bytes");
            Equal(MessageType.PanelTransform, frame.Type, "frame.Type");
        }

        private static void RoundTripGuids()
        {
            // Guid.ToByteArray uses a mixed-endian layout. The protocol copies the
            // raw bytes, so the reader must reproduce the identical Guid value.
            var session = new Guid("00112233-4455-6677-8899-aabbccddeeff");
            var correlation = new Guid("ffeeddcc-bbaa-9988-7766-554433221100");

            var bytes = MessageSerializer.Serialize(
                (byte)MessageType.Hello, session, 0u, 0ul, Array.Empty<byte>(), correlation);

            var frame = MessageSerializer.Deserialize(bytes);
            Equal(session, frame.Header.sessionId, "sessionId");
            Equal(correlation, frame.Header.correlationId, "correlationId");

            // Verify raw layout: the first 4 bytes of a Guid are its Data1 (LE).
            Equal((byte)0x33, bytes[ProtocolV1.OFFSET_SESSION_ID + 0], "session byte 0");
            Equal((byte)0x22, bytes[ProtocolV1.OFFSET_SESSION_ID + 1], "session byte 1");
            Equal((byte)0x11, bytes[ProtocolV1.OFFSET_SESSION_ID + 2], "session byte 2");
            Equal((byte)0x00, bytes[ProtocolV1.OFFSET_SESSION_ID + 3], "session byte 3");
        }

        private static void EmptyPayload()
        {
            var session = Guid.NewGuid();
            var bytes = MessageSerializer.Serialize(
                (byte)MessageType.Heartbeat, session, 1u, 42ul, null);

            Equal(ProtocolV1.HEADER_SIZE, bytes.Length, "frame length");

            var frame = MessageSerializer.Deserialize(bytes);
            Equal((ushort)0, frame.Header.payloadLength, "payloadLength");
            Equal(0, frame.Payload.Length, "payload length");
        }

        private static void BinaryPayload()
        {
            var payload = new byte[256];
            for (int i = 0; i < payload.Length; i++)
            {
                payload[i] = (byte)(i & 0xFF);
            }

            var bytes = MessageSerializer.Serialize(
                (byte)MessageType.PlaybackState, Guid.NewGuid(), 5u, 9ul, payload);

            var frame = MessageSerializer.Deserialize(bytes);
            True(frame.Payload.SequenceEqual(payload), "payload round-trip");
        }

        private static void MaxPayload()
        {
            var payload = new byte[ProtocolV1.MAX_PAYLOAD_SIZE];
            payload[0] = 0xAA;
            payload[^1] = 0xBB;

            var bytes = MessageSerializer.Serialize(
                (byte)MessageType.Subtitle, Guid.NewGuid(), 3u, 1ul, payload);

            Equal(ProtocolV1.HEADER_SIZE + ProtocolV1.MAX_PAYLOAD_SIZE, bytes.Length,
                "frame length at max payload");

            var frame = MessageSerializer.Deserialize(bytes);
            Equal((ushort)65535, frame.Header.payloadLength, "payloadLength");
            Equal((byte)0xAA, frame.Payload[0], "first payload byte");
            Equal((byte)0xBB, frame.Payload[^1], "last payload byte");
        }

        private static void OversizedPayloadRejected()
        {
            var payload = new byte[ProtocolV1.MAX_PAYLOAD_SIZE + 1];
            Throws<ArgumentException>(() => MessageSerializer.Serialize(
                (byte)MessageType.Subtitle, Guid.NewGuid(), 0u, 0ul, payload));
        }

        private static void TruncatedHeaderRejected()
        {
            var full = MessageSerializer.Serialize(
                (byte)MessageType.Hello, Guid.NewGuid(), 0u, 0ul, Array.Empty<byte>());

            var truncated = new byte[ProtocolV1.HEADER_SIZE - 1];
            Array.Copy(full, truncated, truncated.Length);

            Throws<ArgumentException>(() => MessageSerializer.DeserializeHeader(truncated));
            Throws<ArgumentException>(() => MessageSerializer.Deserialize(truncated));
        }

        private static void TruncatedPayloadRejected()
        {
            var payload = new byte[100];
            var full = MessageSerializer.Serialize(
                (byte)MessageType.Play, Guid.NewGuid(), 0u, 0ul, payload);

            // Header claims 100 payload bytes but we hand over only 10.
            var truncated = new byte[ProtocolV1.HEADER_SIZE + 10];
            Array.Copy(full, truncated, truncated.Length);

            Throws<ArgumentException>(() => MessageSerializer.Deserialize(truncated));

            // The header alone still parses: length validation belongs to Deserialize.
            var header = MessageSerializer.DeserializeHeader(truncated);
            Equal((ushort)100, header.payloadLength, "declared payloadLength");
        }

        private static void WrongVersionRejected()
        {
            var bytes = MessageSerializer.Serialize(
                (byte)MessageType.Hello, Guid.NewGuid(), 0u, 0ul, Array.Empty<byte>());

            bytes[ProtocolV1.OFFSET_VERSION] = 99;

            Throws<ArgumentException>(() => MessageSerializer.DeserializeHeader(bytes));
            Throws<ArgumentException>(() => MessageSerializer.Deserialize(bytes));
        }

        private static void NullBufferRejected()
        {
            Throws<ArgumentNullException>(() => MessageSerializer.DeserializeHeader(null!));
        }

        private static void TryDeserializeHeaderSafe()
        {
            False(MessageSerializer.TryDeserializeHeader(null!, out var h1), "null buffer");
            True(h1 == null, "header stays null for null buffer");

            False(MessageSerializer.TryDeserializeHeader(new byte[10], out var h2), "short buffer");
            True(h2 == null, "header stays null for short buffer");

            var bad = new byte[ProtocolV1.HEADER_SIZE];
            bad[ProtocolV1.OFFSET_VERSION] = 7;
            False(MessageSerializer.TryDeserializeHeader(bad, out var h3), "bad version");
            True(h3 == null, "header stays null for bad version");
        }

        private static void TryDeserializeHeaderValid()
        {
            var session = Guid.NewGuid();
            var bytes = MessageSerializer.Serialize(
                (byte)MessageType.ModeSwitch, session, 12u, 34ul, new byte[] { 1 });

            True(MessageSerializer.TryDeserializeHeader(bytes, out var header), "try parse");
            Equal(session, header!.sessionId, "sessionId");
            Equal(12u, header.sequenceNumber, "sequenceNumber");
            Equal((ushort)1, header.payloadLength, "payloadLength");
        }

        private static void LittleEndianOnWire()
        {
            var bytes = MessageSerializer.Serialize(
                (byte)MessageType.IMUData, Guid.Empty, 0x01020304u, 0x0102030405060708ul,
                Array.Empty<byte>());

            Equal((byte)0x04, bytes[ProtocolV1.OFFSET_SEQUENCE + 0], "seq byte 0 (LSB)");
            Equal((byte)0x03, bytes[ProtocolV1.OFFSET_SEQUENCE + 1], "seq byte 1");
            Equal((byte)0x02, bytes[ProtocolV1.OFFSET_SEQUENCE + 2], "seq byte 2");
            Equal((byte)0x01, bytes[ProtocolV1.OFFSET_SEQUENCE + 3], "seq byte 3 (MSB)");

            // 0x0102030405060708 little-endian => 08 07 06 05 04 03 02 01
            Equal((byte)0x08, bytes[ProtocolV1.OFFSET_TIMESTAMP + 0], "ts byte 0 (LSB)");
            Equal((byte)0x07, bytes[ProtocolV1.OFFSET_TIMESTAMP + 1], "ts byte 1");
            Equal((byte)0x01, bytes[ProtocolV1.OFFSET_TIMESTAMP + 7], "ts byte 7 (MSB)");
        }

        private static void SequenceWrap()
        {
            var session = Guid.NewGuid();
            uint[] values = { 0u, 1u, uint.MaxValue, 0u };

            foreach (var v in values)
            {
                var bytes = MessageSerializer.Serialize(
                    (byte)MessageType.PoseUpdate, session, v, 0ul, new byte[] { 0xFF });

                var frame = MessageSerializer.Deserialize(bytes);
                Equal(v, frame.Header.sequenceNumber, $"sequence {v}");
                Equal(session, frame.Header.sessionId, "session preserved");
            }
        }

        private static void SplitTwoFrames()
        {
            var session = Guid.NewGuid();

            var a = MessageSerializer.Serialize(
                (byte)MessageType.Hello, session, 1u, 10ul, new byte[] { 1, 2 });
            var b = MessageSerializer.Serialize(
                (byte)MessageType.PoseUpdate, session, 2u, 20ul, new byte[] { 3, 4, 5 });

            var stream = new List<byte>();
            stream.AddRange(a);
            stream.AddRange(b);

            True(MessageSerializer.TrySplitFrames(stream, out var frames), "split succeeds");
            Equal(2, frames.Count, "frame count");
            Equal(MessageType.Hello, frames[0].Type, "frame 0 type");
            Equal(MessageType.PoseUpdate, frames[1].Type, "frame 1 type");
            True(frames[0].Payload.SequenceEqual(new byte[] { 1, 2 }), "frame 0 payload");
            True(frames[1].Payload.SequenceEqual(new byte[] { 3, 4, 5 }), "frame 1 payload");
        }

        private static void SplitPartialFrame()
        {
            var session = Guid.NewGuid();
            var a = MessageSerializer.Serialize(
                (byte)MessageType.Hello, session, 1u, 10ul, new byte[] { 1, 2 });
            var b = MessageSerializer.Serialize(
                (byte)MessageType.PoseUpdate, session, 2u, 20ul, new byte[] { 3, 4, 5 });

            var stream = new List<byte>();
            stream.AddRange(a);
            stream.AddRange(b.Take(b.Length - 2)); // chop the tail off frame b

            False(MessageSerializer.TrySplitFrames(stream, out _), "partial frame detected");
        }

        private static void TrailingBytesIgnored()
        {
            var payload = new byte[] { 9, 9, 9 };
            var bytes = MessageSerializer.Serialize(
                (byte)MessageType.Seek, Guid.NewGuid(), 1u, 1ul, payload);

            var padded = new byte[bytes.Length + 8];
            Array.Copy(bytes, padded, bytes.Length);

            var frame = MessageSerializer.Deserialize(padded);
            Equal(3, frame.Payload.Length, "only declared payload is returned");
            True(frame.Payload.SequenceEqual(payload), "payload intact");
        }

        private static void DefaultCorrelation()
        {
            var bytes = MessageSerializer.Serialize(
                (byte)MessageType.Heartbeat, Guid.NewGuid(), 0u, 0ul, Array.Empty<byte>());

            var header = MessageSerializer.DeserializeHeader(bytes);
            Equal(Guid.Empty, header.correlationId, "correlationId defaults to Guid.Empty");
        }

        // ------------------------------------------------------------- helpers

        private static void Equal<T>(T expected, T actual, string what)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
            {
                throw new Exception($"{what}: expected <{expected}>, got <{actual}>");
            }
        }

        private static void True(bool condition, string what)
        {
            if (!condition)
            {
                throw new Exception($"{what}: expected true, got false");
            }
        }

        private static void False(bool condition, string what)
        {
            if (condition)
            {
                throw new Exception($"{what}: expected false, got true");
            }
        }

        private static void Throws<TException>(Action action) where TException : Exception
        {
            try
            {
                action();
            }
            catch (TException)
            {
                return;
            }
            catch (Exception ex)
            {
                throw new Exception(
                    $"expected {typeof(TException).Name}, got {ex.GetType().Name}: {ex.Message}");
            }

            throw new Exception($"expected {typeof(TException).Name}, but nothing was thrown");
        }
    }
}
