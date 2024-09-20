namespace DqbReader.PackFiles
	{
	public class PackCursorItem : PackItem
		{
		public PackCursorItem(PackFile pack, Int32 offset)
			: base(pack, offset, PackItemType.Cursor)
			{
			}

		public DqbPalette GetValue() => new DqbCursor(this);
		}
	}
