namespace DqbReader.PackFiles
	{
	public class PackUserItem : PackItem
		{
		public PackUserItem(PackFile pack, Int32 offset)
			: base(pack, offset, PackItemType.User)
			{
			}
		}
	}
