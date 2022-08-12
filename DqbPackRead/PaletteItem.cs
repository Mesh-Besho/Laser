using SixLabors.ImageSharp.PixelFormats;

namespace DqbPackRead
	{
	internal class PaletteItem : Item
		{
		public override Int32 Size => 768;

		public PaletteItem(Pack pack, int offset)
			: base(pack, offset, ItemType.Palette)
			{
			}

		public override String PreferredExtension => "pal";

		public DqbPalette GetValue()
			{
			var Data = ReadData();
			var Colors = new Rgb24[256];

			for(var i = 0; i < 256;i++)
				{
				var R = (Byte)(Data[i * 3] * 4);
				var G = (Byte)(Data[i * 3 + 1] * 4);
				var B = (Byte)(Data[i * 3 + 2] * 4);
				Colors[i] = new Rgb24(R, G, B);
				}

			return new DqbPalette(Colors);
			}
		}

	public class DqbPalette
		{
		public Rgb24[] Colors { get; }

		public DqbPalette(Rgb24[] colors)
			{
			if (colors == null || colors.Length != 256)
				throw new ArgumentOutOfRangeException(nameof(colors));

			Colors = colors;
			}
		}
	}