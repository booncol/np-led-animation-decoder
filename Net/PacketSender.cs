using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

namespace NpLedAnimationDecoder.Net
{
    public sealed class PacketSender : IDisposable
    {
        private readonly object _thisLock = new object();

        private PacketWriter _writer;
        private UdpClient _client;

        public PacketSender(string address)
        {
            string[] addressParts = address.Split(':');
            string ipAddress = addressParts[0];
            int port = int.Parse(addressParts[1]);

            _writer = new PacketWriter();
            _client = new UdpClient
            {
                ExclusiveAddressUse = true
            };
            _client.Connect(new IPEndPoint(IPAddress.Parse(ipAddress), port));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SendFrame(ILedFrame frame, bool splitStrips)
        {
            lock (_thisLock)
            {
                _writer.WriteFrame(frame, SendTo, splitStrips);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void SendTo(byte[] buffer, int size)
        {
            _client.Send(buffer, size);
        }

        #region IDisposable

        ~PacketSender()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void Dispose(bool disposing)
        {
            if (!disposing)
            {
                return;
            }

            lock (_thisLock)
            {
                _client?.Dispose();
                _client = null;

                _writer?.Dispose();
                _writer = null;
            }
        }

        #endregion
    }
}
