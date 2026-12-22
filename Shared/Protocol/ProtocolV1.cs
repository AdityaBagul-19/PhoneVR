using System;
using System.Buffers.Binary;
using System.Collections.Generic;

namespace PhoneVR.Networking.Protocol
{
    /// <summary>
    /// PhoneVR communication protocol version 1.
    ///
    /// Wire format (all integers little-endian):
    ///
    ///   offset  size  field
    ///   ------  ----  -----------------------------------------
    ///        0     1  protocolVersion
    ///        1     1  messageType
    ///        2    16  sessionId          (Guid.ToByteArray order)
    ///       18     4  sequenceNumber     (uint32)
    ///       22     8  senderTimestampMs   (uint64)
    ///       30    16  correlationId      (Guid.ToByteArray order)
    ///       46     2  payloadLength      (uint16)
    ///   ------  ----  -----------------------------------------
    ///       48   ...  payload
    ///
    /// This file is intentionally free of any UnityEngine dependency so that it
    /// can be compiled by both the Unity phone client and the .NET Windows host.
    /// Do not add `using UnityEngine;` here.
    /// </summary>
    public static class ProtocolV1
    {
        public const byte PROTOCOL_VERSION = 1;

        /// <summary>Fixed header size in bytes. 1+1+16+4+8+16+2 = 48.</summary>
        public const int HEADER_SIZE = 48;

        /// <summary>Largest payload representable by the uint16 length field.</summary>
        public const int MAX_PAYLOAD_SIZE = ushort.MaxValue;

        // Field offsets. Kept public so tests can assert against them directly.
        public const int OFFSET_VERSION = 0;
        public const int OFFSET_TYPE = 1;
        public const int OFFSET_SESSION_ID = 2;
        public const int OFFSET_SEQUENCE = 18;
        public const int OFFSET_TIMESTAMP = 22;
        public const int OFFSET_CORRELATION_ID = 30;
        public const int OFFSET_PAYLOAD_LENGTH = 46;
    }

    /// <summary>
    /// Message types supported by PhoneVR protocol.
    /// </summary>
    public enum MessageType : byte
    {
        // Connection
        Hello = 0x01,
        HelloAck = 0x02,
        Disconnect = 0x03,
        Heartbeat = 0x04,
        HeartbeatAck = 0x05,

        // Tracking (latest-state, UDP-style)
        PoseUpdate = 0x10,
        IMUData = 0x11,

        // Media
        Play = 0x20,
        Pause = 0x21,
        Seek = 0x22,
        Volume = 0x23,
        PlaybackState = 0x24,
        Subtitle = 0x25,

        // Panels (Real Room Mode)
        PanelCreate = 0x30,
        PanelUpdate = 0x31,
        PanelDelete = 0x32,
        PanelTransform = 0x33,

        // Mode switching
        ModeSwitch = 0x40,
        ModeSwitchAck = 0x41,

        // Errors
        Error = 0xFF
    }

    /// <summary>
    /// Protocol-native 3-component vector.
    /// Deliberately not UnityEngine.Vector3 so the type is usable off-device.
    /// </summary>
    [Serializable]
    public struct Vec3
    {
        public float x;
        public float y;
        public float z;

        public Vec3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public static readonly Vec3 zero = new Vec3(0f, 0f, 0f);

        public override string ToString() => $"({x}, {y}, {z})";
    }

    /// <summary>
    /// Protocol-native quaternion. Not UnityEngine.Quaternion.
    /// </summary>
    [Serializable]
    public struct Quat
    {
        public float x;
        public float y;
        public float z;
        public float w;

        public Quat(float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        public static readonly Quat identity = new Quat(0f, 0f, 0f, 1f);

        public override string ToString() => $"({x}, {y}, {z}, {w})";
    }

    /// <summary>
    /// Protocol message header.
    /// </summary>
    [Serializable]
    public class MessageHeader
    {
        public byte protocolVersion;
        public byte messageType;
        public Guid sessionId;
        public uint sequenceNumber;
        public ulong senderTimestampMs;
        public Guid correlationId;
        public ushort payloadLength;
    }

    /// <summary>
    /// A decoded frame: header plus the payload bytes that followed it.
    /// </summary>
    public sealed class ProtocolFrame
    {
        public MessageHeader Header { get; }
        public byte[] Payload { get; }

        public ProtocolFrame(MessageHeader header, byte[] payload)
        {
            Header = header;
            Payload = payload ?? Array.Empty<byte>();
        }

        public MessageType Type => (MessageType)Header.messageType;
    }

    /// <summary>
    /// Pose data sent from phone to laptop for synchronization.
    /// This is replaceable state (latest wins), not an event log.
    /// </summary>
    [Serializable]
    public class PoseUpdateMessage
    {
        public Quat headRotation;
        public Vec3 headPosition;
        public ulong timestampMs;
        public float confidence;
    }

    /// <summary>
    /// Media playback state shared between Cinema and Real Room modes.
    /// When switching modes, this state is preserved.
    /// </summary>
    [Serializable]
    public class PlaybackStateMessage
    {
        public string videoPath = string.Empty;
        public double playbackPositionSeconds;
        public bool isPlaying;
        public float volume;
        public int subtitleTrackIndex;
        public float aspectRatio;
    }

    /// <summary>
    /// Panel transform data for Real Room Mode.
    /// </summary>
    [Serializable]
    public class PanelTransformMessage
    {
        public Guid panelId;
        public Vec3 position;
        public Quat rotation;
        public Vec3 scale;
        public bool isSelected;
    }

    /// <summary>
    /// Creates and parses binary PhoneVR frames.
    /// </summary>
    public static class MessageSerializer
    {
        /// <summary>
        /// Serializes a frame. Throws <see cref="ArgumentException"/> when the payload
        /// exceeds the uint16 length field.
        /// </summary>
        public static byte[] Serialize(byte messageType, Guid sessionId, uint sequenceNumber,
            ulong timestamp, byte[] payload, Guid correlationId = default)
        {
            int payloadLength = payload?.Length ?? 0;
            if (payloadLength > ProtocolV1.MAX_PAYLOAD_SIZE)
            {
                throw new ArgumentException(
                    $"Payload of {payloadLength} bytes exceeds the maximum of {ProtocolV1.MAX_PAYLOAD_SIZE}.",
                    nameof(payload));
            }

            var buffer = new byte[ProtocolV1.HEADER_SIZE + payloadLength];
            var span = new Span<byte>(buffer);

            span[ProtocolV1.OFFSET_VERSION] = ProtocolV1.PROTOCOL_VERSION;
            span[ProtocolV1.OFFSET_TYPE] = messageType;

            // Guid.ToByteArray() is a fixed 16-byte layout; copy it verbatim so the
            // reader can rebuild the identical Guid on the other side.
            sessionId.ToByteArray().CopyTo(span.Slice(ProtocolV1.OFFSET_SESSION_ID, 16));
            correlationId.ToByteArray().CopyTo(span.Slice(ProtocolV1.OFFSET_CORRELATION_ID, 16));

            BinaryPrimitives.WriteUInt32LittleEndian(
                span.Slice(ProtocolV1.OFFSET_SEQUENCE, 4), sequenceNumber);
            BinaryPrimitives.WriteUInt64LittleEndian(
                span.Slice(ProtocolV1.OFFSET_TIMESTAMP, 8), timestamp);
            BinaryPrimitives.WriteUInt16LittleEndian(
                span.Slice(ProtocolV1.OFFSET_PAYLOAD_LENGTH, 2), (ushort)payloadLength);

            if (payloadLength > 0)
            {
                payload.CopyTo(span.Slice(ProtocolV1.HEADER_SIZE));
            }

            return buffer;
        }

        /// <summary>
        /// Parses a complete frame (header + payload).
        /// Throws <see cref="ArgumentException"/> for truncated or inconsistent buffers.
        /// </summary>
        public static ProtocolFrame Deserialize(byte[] buffer)
        {
            var header = DeserializeHeader(buffer);

            int available = buffer.Length - ProtocolV1.HEADER_SIZE;
            if (header.payloadLength > available)
            {
                throw new ArgumentException(
                    $"Frame declares a {header.payloadLength}-byte payload but only {available} bytes are available.",
                    nameof(buffer));
            }

            var payload = new byte[header.payloadLength];
            if (header.payloadLength > 0)
            {
                Array.Copy(buffer, ProtocolV1.HEADER_SIZE, payload, 0, header.payloadLength);
            }

            return new ProtocolFrame(header, payload);
        }

        /// <summary>
        /// Parses only the fixed header. Validates the version byte and the length field.
        /// </summary>
        public static MessageHeader DeserializeHeader(byte[] buffer)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException(nameof(buffer));
            }

            if (buffer.Length < ProtocolV1.HEADER_SIZE)
            {
                throw new ArgumentException(
                    $"Buffer of {buffer.Length} bytes is smaller than the {ProtocolV1.HEADER_SIZE}-byte header.",
                    nameof(buffer));
            }

            var span = new ReadOnlySpan<byte>(buffer);

            byte version = span[ProtocolV1.OFFSET_VERSION];
            if (version != ProtocolV1.PROTOCOL_VERSION)
            {
                throw new ArgumentException(
                    $"Unsupported protocol version {version}; expected {ProtocolV1.PROTOCOL_VERSION}.",
                    nameof(buffer));
            }

            return new MessageHeader
            {
                protocolVersion = version,
                messageType = span[ProtocolV1.OFFSET_TYPE],
                sessionId = new Guid(span.Slice(ProtocolV1.OFFSET_SESSION_ID, 16).ToArray()),
                sequenceNumber = BinaryPrimitives.ReadUInt32LittleEndian(
                    span.Slice(ProtocolV1.OFFSET_SEQUENCE, 4)),
                senderTimestampMs = BinaryPrimitives.ReadUInt64LittleEndian(
                    span.Slice(ProtocolV1.OFFSET_TIMESTAMP, 8)),
                correlationId = new Guid(span.Slice(ProtocolV1.OFFSET_CORRELATION_ID, 16).ToArray()),
                payloadLength = BinaryPrimitives.ReadUInt16LittleEndian(
                    span.Slice(ProtocolV1.OFFSET_PAYLOAD_LENGTH, 2))
            };
        }

        /// <summary>
        /// Non-throwing header parse, for hostile/untrusted input on the network path.
        /// </summary>
        public static bool TryDeserializeHeader(byte[]? buffer, out MessageHeader? header)
        {
            header = null;
            if (buffer == null || buffer.Length < ProtocolV1.HEADER_SIZE)
            {
                return false;
            }

            try
            {
                header = DeserializeHeader(buffer);
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        /// <summary>
        /// Splits a byte stream into frames. Returns false if the stream ends mid-frame.
        /// </summary>
        public static bool TrySplitFrames(IReadOnlyList<byte> stream, out List<ProtocolFrame> frames)
        {
            frames = new List<ProtocolFrame>();
            if (stream == null)
            {
                return false;
            }

            int offset = 0;
            while (stream.Count - offset >= ProtocolV1.HEADER_SIZE)
            {
                var headerBytes = new byte[ProtocolV1.HEADER_SIZE];
                for (int i = 0; i < ProtocolV1.HEADER_SIZE; i++)
                {
                    headerBytes[i] = stream[offset + i];
                }

                if (!TryDeserializeHeader(headerBytes, out var header) || header == null)
                {
                    return false;
                }

                int frameLength = ProtocolV1.HEADER_SIZE + header.payloadLength;
                if (stream.Count - offset < frameLength)
                {
                    return false;
                }

                var frameBytes = new byte[frameLength];
                for (int i = 0; i < frameLength; i++)
                {
                    frameBytes[i] = stream[offset + i];
                }

                frames.Add(Deserialize(frameBytes));
                offset += frameLength;
            }

            return offset == stream.Count;
        }
    }
}
