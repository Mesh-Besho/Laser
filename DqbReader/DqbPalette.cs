using SixLabors.ImageSharp.PixelFormats;
using DqbReader.PackFiles;

namespace DqbReader
	{
	public class DqbPalette
		{
		public Rgb24[] Colors { get; }

		public DqbPalette()
			{
			Colors = Enumerable.Repeat(new Rgb24(), 256).ToArray();
			}

		public DqbPalette(Rgb24[] colors)
			{
			if (colors == null || colors.Length != 256)
				throw new ArgumentOutOfRangeException(nameof(colors));

			Colors = colors;
			}

		public DqbPalette(PackPaletteItem pack)
			{
			Colors = new Rgb24[256];

			var Data = pack.ReadData();

			for (var i = 0; i < 256; i++)
				{
				var R = (Byte)(Data[i * 3] * 4);
				var G = (Byte)(Data[i * 3 + 1] * 4);
				var B = (Byte)(Data[i * 3 + 2] * 4);
				Colors[i] = new Rgb24(R, G, B);
				}
			}
		}
	}
