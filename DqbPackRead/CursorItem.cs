namespace DqbPackRead
	{
	internal class CursorItem : Item
		{
		public CursorItem(Pack pack, Int32 offset)
			: base(pack, offset, ItemType.Cursor)
			{
			}
		}
	}
