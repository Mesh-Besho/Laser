namespace DqbReader.PackFiles
	{
	public class PackUserItem : PackItem
		{
		public PackUserItem(PackFile pack, int offset)
			: base(pack, offset, PackItemType.User)
			{
			}
		}
	}
