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

		public void RenderConsole(Char c)
			{
			var Index = Encoding.ASCII.GetBytes(new[] { c })[0];

			var Glyph = Glyphs[Index];
			var Width = Widths[Index];

			for (var row = 0; row < Height; row++)
				{
				for (var col = 0; col < Width; col++)
					{
					var Yes = (Glyph[row] & (Byte)(1 << (7 - col))) > 0; 
					Console.Write(Yes ? '*' : ' ');
					}

				Console.WriteLine();
				}
			}
		}
	}
