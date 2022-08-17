namespace DqbReader.PackFiles
	{
	public class PackSoundItem : PackItem
		{
		public PackSoundItem(PackFile pack, int offset)
			: base(pack, offset, PackItemType.Sound)
			{
			}
		}
	}
