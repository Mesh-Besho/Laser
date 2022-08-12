using System.Text;

namespace DqbPackRead
	{
	public class Pack : IDisposable
		{
		private Boolean _Disposed;
		private FileStream _Stream;

		public String Path { get; }
		public Item[] Contents { get; }

		private Pack(String filename, FileStream stream)
			{
			Path = filename;
			_Stream = stream;

			Contents = ReadContents();
			}

		private Item[] ReadContents()
			{
			var HeaderBytes = new Byte[1024 + 7 + 1];
			_Stream.Read(HeaderBytes, 0, HeaderBytes.Length);

			var Magic = Encoding.ASCII.GetString(HeaderBytes, 0, 7);

			if (Magic != "DQBPaCk")
				throw new Exception("Not a DQP pack");

			var Count = HeaderBytes[7];
			var Offsets = new Int32[Count];

			for (var i = 0; i < Count; i++)
				Offsets[i] = BitConverter.ToInt32(HeaderBytes, 8 + (i * 4));

			return Offsets
				.Select(o => ReadItem(_Stream, o))
				.ToArray();
			}

		private Item ReadItem(FileStream stream, Int32 offset)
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

		private Item ReadSoundItem(FileStream f, Int32 offset)
			{
			return new SoundItem(this, offset);
			}

		private Item ReadImageItem(FileStream f, Int32 offset)
			{
			var Header = new Byte[4];
			f.Read(Header, 0, 4);
			var Width = BitConverter.ToInt16(Header, 0);
			var Height = BitConverter.ToInt16(Header, 2);
			return new ImageItem(this, offset, Width, Height);
			}

		private Item ReadUserItem(FileStream f, Int32 offset)
			{
			return new UserItem(this, offset);
			}

		private Item ReadCursorItem(FileStream f, Int32 offset)
			{
			return new CursorItem(this, offset);
			}

		private Item ReadBlendMapItem(FileStream f, Int32 offset)
			{
			return new BlendMapItem(this, offset);
			}

		private Item ReadPaletteItem(FileStream f, Int32 offset)
			{
			return new PaletteItem(this, offset);
			}

		private FontItem ReadFontItem(FileStream f, Int32 offset)
			{
			return new FontItem(this, offset);
			}

		public static Pack Open(String filename)
			{
			var Stream = File.OpenRead(filename);
			return new Pack(filename, Stream);
			}

		public void Dispose()
			{
			if (_Disposed)
				return;

			_Stream?.Dispose();

			_Disposed = true;
			GC.SuppressFinalize(this);
			}

		~Pack()
			{
			Dispose();
			}

		internal byte[] ReadItemData(Item item, int offset, Int32 length)
			{
			_Stream.Seek(offset, SeekOrigin.Begin);

			var Input = new RleStream(_Stream, "");

			var Data = new Byte[length];
			Input.Read(Data, 0, length);

			return Data;
			}
		}

	internal class BlendMapItem : Item
		{
		public BlendMapItem(Pack pack, int offset)
			: base(pack, offset, ItemType.BlendMap)
			{
			}
		}

	internal class UserItem : Item
		{
		public UserItem(Pack pack, int offset)
			: base(pack, offset, ItemType.User)
			{
			}
		}

	internal class SoundItem : Item
		{
		public SoundItem(Pack pack, int offset)
			: base(pack, offset, ItemType.Sound)
			{
			}
		}

	internal class Program
		{
		static void Main(string[] args)
			{
			var Directory = "../../../../OldAssets";

			using (var f = Pack.Open(Path.Combine(Directory, "Laser.ldt")))
				{
				foreach (var item in f.Contents)
					Console.WriteLine($"{item.Type}, {item.Size}");

				var Palettes = ReadPalettes(f);

				var FileIndex = 0;

				foreach (var img in f.Contents.OfType<ImageItem>())
					{
					for (var pi = 0; pi < Palettes.Length; pi++)
						{
						var OutputFile = Path.Combine(Directory, $"Output{FileIndex:00}-{pi:00}.{img.PreferredExtension}");
						img.SaveConverted(OutputFile, Palettes[pi]);
						}

					FileIndex++;
					}
				}
			}

		private static DqbPalette[] ReadPalettes(Pack pack)
			{
			return pack.Contents
				.OfType<PaletteItem>()
				.Select(p => p.GetValue())
				.ToArray();
			}
		}

	public enum ItemType
		{
		Font,
		Image,
		Sound,
		Palette,
		BlendMap,
		Cursor,
		User
		}

	public class Item
		{
		public Pack Pack { get; }
		public ItemType Type { get; }
		
		private Int32 _Offset;

		protected virtual Int32 DataOffset => _Offset + 4;

		public virtual String PreferredExtension => "dat";

		public virtual Int32 Size => 0;

		internal Item(Pack pack, Int32 offset, ItemType type)
			{
			Pack = pack;
			Type = type;
			_Offset = offset;
			}

		public Byte[] ReadData() => Pack.ReadItemData(this, DataOffset, Size);

		public void SaveRaw(String outputFile)
			{
			var OutputData = ReadData();
			File.WriteAllBytes(outputFile, OutputData);
			}

		public virtual Boolean CanConvert => false;

		public virtual void SaveConverted(String outputFile)
			{
			throw new NotSupportedException();
			}
		}

	internal class FontItem : Item
		{
		internal FontItem(Pack pack, Int32 offset)
			: base(pack, offset, ItemType.Font)
			{
			}
		}
	}