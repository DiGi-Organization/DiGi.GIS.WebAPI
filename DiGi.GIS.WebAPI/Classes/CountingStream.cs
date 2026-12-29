using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.WebAPI.Classes
{
    /// <summary>
    /// Passes everything to another stream and counts the bytes written through it. Disposing it leaves the other stream open.
    /// </summary>
    public sealed class CountingStream : Stream
    {
        private readonly Stream stream;

        /// <summary>
        /// Initializes a new instance of the <see cref="CountingStream"/> class.
        /// </summary>
        /// <param name="stream">The stream that receives the bytes.</param>
        public CountingStream(Stream stream)
        {
            this.stream = stream;
        }

        /// <inheritdoc />
        public override bool CanRead => stream.CanRead;

        /// <inheritdoc />
        public override bool CanSeek => stream.CanSeek;

        /// <inheritdoc />
        public override bool CanWrite => stream.CanWrite;

        /// <summary>
        /// Gets the number of bytes written through this stream.
        /// </summary>
        public long Count { get; private set; }

        /// <inheritdoc />
        public override long Length => stream.Length;

        /// <inheritdoc />
        public override long Position
        {
            get => stream.Position;
            set => stream.Position = value;
        }

        /// <inheritdoc />
        public override void Flush()
        {
            stream.Flush();
        }

        /// <inheritdoc />
        public override Task FlushAsync(CancellationToken cancellationToken)
        {
            return stream.FlushAsync(cancellationToken);
        }

        /// <inheritdoc />
        public override int Read(byte[] buffer, int offset, int count)
        {
            return stream.Read(buffer, offset, count);
        }

        /// <inheritdoc />
        public override long Seek(long offset, SeekOrigin origin)
        {
            return stream.Seek(offset, origin);
        }

        /// <inheritdoc />
        public override void SetLength(long value)
        {
            stream.SetLength(value);
        }

        /// <inheritdoc />
        public override void Write(byte[] buffer, int offset, int count)
        {
            stream.Write(buffer, offset, count);
            Count += count;
        }

        /// <inheritdoc />
        public override void Write(ReadOnlySpan<byte> buffer)
        {
            stream.Write(buffer);
            Count += buffer.Length;
        }

        /// <inheritdoc />
        public override async Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            await stream.WriteAsync(buffer.AsMemory(offset, count), cancellationToken);
            Count += count;
        }

        /// <inheritdoc />
        public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
        {
            await stream.WriteAsync(buffer, cancellationToken);
            Count += buffer.Length;
        }
    }
}
