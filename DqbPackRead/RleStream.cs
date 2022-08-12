namespace DqbPackRead
	{
	internal class RleStream : Stream
		{
		private FileStream stream;

		private Queue<Byte> _Buffer;

		public RleStream(FileStream stream, String password)
			{
			this.stream = stream;
			_Buffer = new Queue<Byte>();
			}

		public override void Flush()
			{
			throw new NotImplementedException();
			}

		public override Int32 Read(Byte[] buffer, Int32 offset, Int32 count)
			{
			var ReadCount = 0;
			var WriteOffset = 0;

			while(ReadCount < count)
				{ 
				if(_Buffer.Count > 0)
					{
					var FromBuffer = (Int32)Math.Min(_Buffer.Count, count - ReadCount);

					for (var i = 0; i < FromBuffer; i++)
						buffer[WriteOffset++] = _Buffer.Dequeue();

					ReadCount += FromBuffer;
					continue;
					}

				var b = (Byte)stream.ReadByte();

				if (b == 255)
					{
					var c = stream.ReadByte();
					var v = (Byte)stream.ReadByte();

					var FromRun = (Int32)Math.Min(c, count - ReadCount);

					for (var i = 0; i < FromRun; i++)
						buffer[WriteOffset++] = v;

					ReadCount += FromRun;
					c -= FromRun;

					for (var i = 0; i < c; i++)
						_Buffer.Enqueue(v);

					continue;
					}

				buffer[WriteOffset++] = b;
				ReadCount++;
				}

			return ReadCount;
			}

		public override Int64 Seek(Int64 offset, SeekOrigin origin)
			{
			throw new NotImplementedException();
			}

		public override void SetLength(Int64 value)
			{
			throw new NotImplementedException();
			}

		public override void Write(Byte[] buffer, Int32 offset, Int32 count)
			{
			throw new NotImplementedException();
			}

		public override Boolean CanRead => true;

		public override Boolean CanSeek => throw new NotImplementedException();

		public override Boolean CanWrite => throw new NotImplementedException();

		public override Int64 Length => throw new NotImplementedException();

		public override Int64 Position { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
		}
	}