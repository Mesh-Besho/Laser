using DqbReader.PackFiles;
using System.Diagnostics;
using System.Text;

namespace DqbReader
	{
	public class DqbCursor : DqbPalette
		{
		public static DqbCursor Default => new DqbCursor(_DefaultData);

		private static readonly Byte[] _DefaultData = 
			[
			0xFF, 0x3F, 0xFF, 0x1F, 0xFF, 0x0F, 0xFF, 0x07,
			0xFF, 0x03, 0xFF, 0x01, 0xFF, 0x00, 0x7F, 0x00,
			0x3F, 0x00, 0x7F, 0x00, 0xFF, 0x0F, 0xFF, 0xBF,
			0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF,
			0x00, 0x00, 0x00, 0x40, 0x00, 0x60, 0x00, 0x70,
			0x00, 0x78, 0x00, 0x7C, 0x00, 0x7E, 0x00, 0x7F,
			0x80, 0x7F, 0x00, 0x70, 0x00, 0x40, 0x00, 0x00,
			0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00
			];

		public Boolean[,] ScreenMask { get; }
		public Boolean[,] CursorMask { get; }

		public DqbCursor(PackCursorItem pack)
			: this(pack.ReadData()) { }

		public DqbCursor(Byte[] data)
			{
			// Implemented based on format description in DIRECTQB.DOC, Appendix C.

			ScreenMask = new Boolean[16, 16];
			CursorMask = new Boolean[16, 16];

			for (var y = 0; y < 16; y++)
				{
				for (var x = 0; x < 16; x++)
					{
					var PixelIndex = (y * 16) + x;
					var ByteIndex = (PixelIndex / 8);
					var BitIndex = PixelIndex % 8;

					if (ByteIndex % 2 == 0)
						ByteIndex++;

					else 
						ByteIndex--;

					ScreenMask[x, y] = (data[ByteIndex] & (Byte)(1 << (7 - BitIndex))) > 0;
					CursorMask[x, y] = (data[ByteIndex + 32] & (Byte)(1 << (7 - BitIndex))) > 0;
					}
				}
			}

		public void RenderConsole(Char white = 'w', Char black = 'b', Char transparent = ' ', Char inverse = '_')
			{
			var Output = new StringBuilder();
			var Index = Encoding.ASCII.GetBytes(new[] { white })[0];

			for (var row = 0; row < 16; row++)
				{
				for (var col = 0; col < 16; col++)
					{
					var Pixel = ScreenMask[col, row]
						? (CursorMask[col, row] ? inverse : transparent)
						: (CursorMask[col, row] ? white : black);

					Output.Append(Pixel);
					}

				Output.AppendLine();
				}

			Console.Write(Output);
			Debug.Write(Output);
			}
		}
	}