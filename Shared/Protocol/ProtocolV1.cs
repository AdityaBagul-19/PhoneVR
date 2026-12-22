using System;
using System.Collections.Generic;

namespace PhoneVR.Networking.Protocol
{
    /// <summary>
    /// PhoneVR communication protocol version 1.
    /// All messages include: version, type, session ID, sequence number,
    /// sender timestamp, and optional correlation ID.
    /// </summary>
    public class ProtocolV1
    {
        public const byte PROTOCOL_VERSION = 1;
        public const int HEADER_SIZE = 48; // Fixed header size (1+1+16+4+8+16+2=48 bytes)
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
    /// Pose data sent from phone to laptop for synchronization.
    /// This is replaceable state (latest wins), not an event log.
    /// </summary>
    [Serializable]
    public class PoseUpdateMessage
    {
        public Quaternion headRotation;
        public Vector3 headPosition;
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
        public string videoPath;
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
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;
        public bool isSelected;
    }

    /// <summary>
    /// Creates a binary message buffer for network transmission.
    /// </summary>
    public static class MessageSerializer
    {
        public static byte[] Serialize(byte messageType, Guid sessionId, uint sequenceNumber,
            ulong timestamp, byte[] payload, Guid correlationId = default)
        {
            var buffer = new List<byte>();

            // Protocol version (1 byte)
            buffer.Add(ProtocolV1.PROTOCOL_VERSION);
            // Message type (1 byte)
            buffer.Add(messageType);
            // Session ID (16 bytes)
            buffer.AddRange(sessionId.ToByteArray());
            // Sequence number (4 bytes)
            buffer.AddRange(BitConverter.GetBytes(sequenceNumber));
            // Sender timestamp (8 bytes)
            buffer.AddRange(BitConverter.GetBytes(timestamp));
            // Correlation ID (16 bytes)
            buffer.AddRange(correlationId == default ? Guid.Empty.ToByteArray() : correlationId.ToByteArray());
            // Payload length (2 bytes)
            buffer.AddRange(BitConverter.GetBytes((ushort)(payload?.Length ?? 0)));
            // Padding to reach HEADER_SIZE (48 bytes)
            while (buffer.Count < ProtocolV1.HEADER_SIZE)
                buffer.Add(0);

            // Payload
            if (payload != null && payload.Length > 0)
                buffer.AddRange(payload);

            return buffer.ToArray();
        }

        public static MessageHeader DeserializeHeader(byte[] buffer)
        {
            if (buffer.Length < ProtocolV1.HEADER_SIZE)
                throw new ArgumentException("Buffer too small for header");

            var header = new MessageHeader
            {
                protocolVersion = buffer[0],
                messageType = buffer[1],
                sessionId = new Guid(buffer.Skip(2).Take(16).ToArray()),
                sequenceNumber = BitConverter.ToUInt32(buffer, 18),
                senderTimestampMs = BitConverter.ToUInt64(buffer, 22),
                correlationId = new Guid(buffer.Skip(30).Take(16).ToArray()),
                payloadLength = BitConverter.ToUInt16(buffer, 46)
            };

            return header;
        }
    }
}
