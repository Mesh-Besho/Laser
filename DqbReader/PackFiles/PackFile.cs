using System.Text;

namespace DqbReader.PackFiles
	{
	public class PackFile : IDisposable
		{
		private Boolean _Disposed;
		private Stream _Stream;
		private Boolean _OwnStream;

		public PackItem[] Contents { get; }
		public IEnumerable<PackSoundItem> Sounds => Contents.OfType<PackSoundItem>();
		public IEnumerable<PackCursorItem> Cursors => Contents.OfType<PackCursorItem>();
		public IEnumerable<PackBlendMapItem> BlendMaps => Contents.OfType<PackBlendMapItem>();
		public IEnumerable<PackFontItem> Fonts => Contents.OfType<PackFontItem>();
		public IEnumerable<PackPaletteItem> Palettes => Contents.OfType<PackPaletteItem>();
		public IEnumerable<PackImageItem> Images => Contents.OfType<PackImageItem>();
		public IEnumerable<PackUserItem> UserObjects => Contents.OfType<PackUserItem>();

		public static PackFile Open(String filename)
			{
			var Stream = File.OpenRead(filename);
			return new PackFile(Stream, true);
			}

		public static PackFile Open(Byte[] data)
			{
			var Buffer = new MemoryStream(data, false);
			return new PackFile(Buffer, true);
			}

		public static PackFile Open(Stream stream, Boolean ownStream = false)
			{
			return new PackFile(stream, ownStream);
			}

		public PackFile(Stream stream, Boolean ownStream = false)
			{
			if (!stream.CanSeek)
				throw new ArgumentException("Stream must be seekable");

			_Stream = stream;
			_OwnStream = ownStream;
			Contents = ReadContents();
			}

		public void Dispose()
			{
			if (_Disposed)
				return;

			if (_OwnStream)
				_Stream?.Dispose();

			_Disposed = true;
			GC.SuppressFinalize(this);
			}

		~PackFile()
			{
			Dispose();
			}

		private PackItem[] ReadContents()
			{
			var HeaderBytes = new Byte[1024 + 7 + 1];
			_Stream.Read(HeaderBytes, 0, HeaderBytes.Length);

			var Magic = Encoding.ASCII.GetString(HeaderBytes, 0, 7);

			if (Magic != "DQBPaCk")
				throw new Exception("Not a DQB pack file");

			var Count = HeaderBytes[7];
			var Offsets = new Int32[Count];

			for (var i = 0; i < Count; i++)
				Offsets[i] = BitConverter.ToInt32(HeaderBytes, 8 + i * 4);

			return Offsets
				.Select(o => ReadItem(_Stream, o))
				.ToArray();
			}

		private PackItem ReadItem(Stream stream, Int32 offset)
			{
			stream.Seek(offset, SeekOrigin.Begin);

			var HeaderBytes = new Byte[4];
			stream.Read(HeaderBytes, 0, HeaderBytes.Length);

			var Magic = Encoding.ASCII.GetString(HeaderBytes, 0, HeaderBytes.Length).Substring(0, 3);

			if (Magic == "FNT")
				return ReadFontItem(stream, offset);

			if (Magic == "IMG")
				return ReadImageItem(stream, offset);

			if (Magic == "SND")
				return ReadSoundItem(stream, offset);

			if (Magic == "PAL")
				return ReadPaletteItem(stream, offset);

			if (Magic == "BMA")
				return ReadBlendMapItem(stream, offset);

			if (Magic == "CUR")
				return ReadCursorItem(stream, offset);

			if (Magic == "USR")
				return ReadUserItem(stream, offset);

			else
				throw new Exception("Unknown packet item type " + Magic);
			}

		private PackItem ReadSoundItem(Stream f, Int32 offset)
			{
			return new PackSoundItem(this, offset);
			}

		private PackItem ReadImageItem(Stream f, Int32 offset)
			{
			var Header = new Byte[4];
			f.Read(Header, 0, 4);
			var Width = BitConverter.ToInt16(Header, 0);
			var Height = BitConverter.ToInt16(Header, 2);
			return new PackImageItem(this, offset, Width, Height);
			}

		private PackItem ReadUserItem(Stream f, Int32 offset)
			{
			return new PackUserItem(this, offset);
			}

		private PackItem ReadCursorItem(Stream f, Int32 offset)
			{
			return new PackCursorItem(this, offset);
			}

		private PackItem ReadBlendMapItem(Stream f, Int32 offset)
			{
			return new PackBlendMapItem(this, offset);
			}

		private PackItem ReadPaletteItem(Stream f, Int32 offset)
			{
			return new PackPaletteItem(this, offset);
			}

		private PackFontItem ReadFontItem(Stream f, Int32 offset)
			{
			return new PackFontItem(this, offset);
			}

		internal Byte[] ReadItemData(PackItem item, Int32 offset, Int32 length)
			{
			_Stream.Seek(offset, SeekOrigin.Begin);

			var Input = new RleStream(_Stream, "");

			var Data = new Byte[length];
			Input.Read(Data, 0, length);

			return Data;
			}
		}
	}
