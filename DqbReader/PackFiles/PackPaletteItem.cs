namespace DqbReader.PackFiles
	{
	public class PackPaletteItem : PackItem
		{
		public override Int32 Size => 768;

		public override String PreferredExtension => "pal";

		public PackPaletteItem(PackFile pack, Int32 offset)
			: base(pack, offset, PackItemType.Palette)
			{
			}

		public DqbPalette GetValue() => new DqbPalette(this);
		}
	}
