using System;
using System.IO;
using System.Text;

namespace Laser
	{
	public class SaveFile : SaveFileSection, IDisposable
		{
		public const Int32 CurrentVersion = 1;

		private FileStream _Stream;
		private FileAccess _Access;

		public Int32 Version { get; }

		public SaveFile(String filename, FileAccess access)
			: base(Guid.Empty)
			{
			try
				{
				_Access = access;

				if (access == FileAccess.Read)
					{
					_Stream = File.OpenRead(filename);

					using (var reader = new BinaryReader(_Stream, Encoding.UTF8, true))
						{
						var Header = reader.ReadBytes(3);

						if (Header[0] != (Byte)'L' || Header[1] != (Byte)'S')
							throw CreateCorruptException("HEADER");

						Version = (Int32)Header[2];
						Read(reader);
						}
					}

				else if (access == FileAccess.Write)
					_Stream = File.Create(filename);

				else
					throw new ArgumentOutOfRangeException(nameof(access));
				}

			catch
				{
				_Stream?.Dispose();
				throw;
				}
			}

		public void Commit()
			{
			if (_Access != FileAccess.Write)
				throw new InvalidOperationException();

			using (var writer = new BinaryWriter(_Stream, Encoding.UTF8, true))
				{
				writer.Write(new[] { (Byte)'L', (Byte)'S', (Byte)CurrentVersion });
				Write(writer);
				}
			}

		public void Dispose() => _Stream.Dispose();
		}
	}
