namespace DqbReader.PackFiles
	{
	public class PackSoundItem : PackItem
		{
		public PackSoundItem(PackFile pack, Int32 offset)
			: base(pack, offset, PackItemType.Sound)
			{
			}
		}
	}
