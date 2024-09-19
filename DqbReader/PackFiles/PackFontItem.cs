namespace DqbReader.PackFiles
	{
	public class PackFontItem : PackItem
		{
		public override Int32 Size => 2305;

		internal PackFontItem(PackFile pack, Int32 offset)
			: base(pack, offset, PackItemType.Font)
			{
			}

		public DqbFont GetValue() => new DqbFont(this);
		}
	}
