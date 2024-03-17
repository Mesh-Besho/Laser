using System.Diagnostics;
using System.Text;
using DqbReader.PackFiles;

namespace DqbReader
	{
	public class DqbFont
		{
		public Byte[][] Glyphs { get; }
		public Byte[] Widths { get; }
		public Byte Height { get; private set; }

		private DqbFont()
			{
			Glyphs = new Byte[256][];
			Widths = new Byte[256];
			}

		public DqbFont(String path)
			: this()
			{
			using var fs = File.OpenRead(path);
			var Data = new Byte[2305];

			var ReadCount = fs.Read(Data, 0, Data.Length);

			if (ReadCount != Data.Length)
				throw new Exception("Could not read font file");

			Load(Data);
			}

		public DqbFont(Byte[] data)
			: this()
			{
			if (data.Length != 2305)
				throw new ArgumentException("Data should be exactly 2305 bytes", nameof(data));

			Load(data);
			}

		public DqbFont(PackFontItem pack)
			: this()
			{
			var Data = pack.ReadData();
			Load(Data);
			}

		private void Load(Byte[] data) 
			{
			for (var i = 0; i < 256; i++)
				{
				Glyphs[i] = new[]
					{
					data[i * 8],
					data[i * 8 + 1],
					data[i * 8 + 2],
					data[i * 8 + 3],
					data[i * 8 + 4],
					data[i * 8 + 5],
					data[i * 8 + 6],
					data[i * 8 + 7],
					};

				Widths[i] = data[i + 2048];
				Height = data[2304];
				}
			}

		public DqbFont CreateBold()
			{
			var Bold = new DqbFont { Height = Height };

			for (var i = 0; i < 256; i++)
				{
				var Normal = Glyphs[i];
				Bold.Glyphs[i] = CreateBoldGlyph(Normal);
				Bold.Widths[i] = Widths[i];
				}

			return Bold;
			}

		private Byte[] CreateBoldGlyph(Byte[] normal)
			{
			var Bold = new Byte[8];

			for (var y = 0; y < 8; y++)
				{
				var NormalByte = normal[y];
				Byte BoldByte = 0x00;

				for (var x = 7; x >= 0; x--)
					{
					var NormalBit = (NormalByte & (Byte)(1 << (7 - x))) > 0;
					var NormalBitLeft = x >= 1 ? ((NormalByte & (Byte)(1 << (8 - x))) > 0) : false;
					BoldByte |= (NormalBit || NormalBitLeft) ? (Byte)(1 << (7 - x)) : (Byte)0;
					}

				Bold[y] = BoldByte;
				}

			return Bold;
			}

		public DqbFont CreateItalic()
			{
			var Italic = new DqbFont { Height = Height };

			for (var i = 0; i < 256; i++)
				{
				var Normal = Glyphs[i];
				Italic.Glyphs[i] = CreateItalicGlyph(Normal);
				Italic.Widths[i] = Widths[i];
				}

			return Italic;
			}

		private Byte[] CreateItalicGlyph(Byte[] normal)
			{
			var Italic = new Byte[8];

			for (var y = 0; y < 8; y++)
				{
				var NormalByte = normal[y];
				Byte ItalicByte = 0x00;

				for (var x = 7; x >= 0; x--)
					{
					Boolean NormalBit = false;

					if (y < 1)
						NormalBit = x >= 2 ? ((NormalByte & (Byte)(1 << (9 - x))) > 0) : false;

					else if (y >= 5)
						NormalBit = (NormalByte & (Byte)(1 << (7 - x))) > 0;

					else
						NormalBit = x >= 1 ? ((NormalByte & (Byte)(1 << (8 - x))) > 0) : false;

					ItalicByte |= (NormalBit) ? (Byte)(1 << (7 - x)) : (Byte)0;
					}

				Italic[y] = ItalicByte;
				}

			return Italic;
			}

		public void RenderConsole(Char c)
			{
			var Output = new StringBuilder();
			var Index = Encoding.ASCII.GetBytes(new[] { c })[0];

			var Glyph = Glyphs[Index];
			var Width = Widths[Index];

			for (var row = 0; row < Height; row++)
				{
				for (var col = 0; col < Width; col++)
					{
					var Yes = (Glyph[row] & (Byte)(1 << (7 - col))) > 0;
					Output.Append(Yes ? '*' : ' ');
					}

				Output.AppendLine();
				}

			Console.Write(Output);
			Debug.Write(Output);
			}
		}
	}
