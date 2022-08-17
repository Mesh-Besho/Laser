namespace DqbReader.PackFiles
	{
	internal class RleStream : Stream
		{
		private readonly FileStream _Stream;
		private readonly Queue<Byte> _Buffer;

		public RleStream(FileStream stream, String password)
			{
			_Stream = stream;
			_Buffer = new Queue<Byte>();
			}

		public override Int32 Read(Byte[] buffer, Int32 offset, Int32 count)
			{
			var ReadCount = 0;
			var WriteOffset = 0;

			while (ReadCount < count)
				{
				if (_Buffer.Count > 0)
					{
					var FromBuffer = Math.Min(_Buffer.Count, count - ReadCount);

					for (var i = 0; i < FromBuffer; i++)
						buffer[WriteOffset++] = _Buffer.Dequeue();

					ReadCount += FromBuffer;
					continue;
					}

				var Value = (Byte)_Stream.ReadByte();

				if (Value == 255)
					{
					var RepeatCount = _Stream.ReadByte();
					var RepeatValue = (Byte)_Stream.ReadByte();

					var FromRun = Math.Min(RepeatCount, count - ReadCount);

					for (var i = 0; i < FromRun; i++)
						buffer[WriteOffset++] = RepeatValue;

					ReadCount += FromRun;
					RepeatCount -= FromRun;

					for (var i = 0; i < RepeatCount; i++)
						_Buffer.Enqueue(RepeatValue);

					continue;
					}

				buffer[WriteOffset++] = Value;
				ReadCount++;
				}

			return ReadCount;
			}

		protected override void Dispose(Boolean disposing)
			{
			base.Dispose(disposing);

			if (disposing)
				_Buffer.Clear();
			}

		public override Boolean CanRead => true;
		public override Boolean CanSeek => false;
		public override Boolean CanWrite => false;

		public override Int64 Seek(Int64 offset, SeekOrigin origin) => throw new NotImplementedException();
		public override void SetLength(Int64 value) => throw new NotImplementedException();
		public override void Write(Byte[] buffer, Int32 offset, Int32 count) => throw new NotImplementedException();
		public override void Flush() => throw new NotImplementedException();
		public override Int64 Length => throw new NotImplementedException();
		public override Int64 Position { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
		}
	}
