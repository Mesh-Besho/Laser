namespace DqbReader.PackFiles
	{
	public class PackImageItem : PackItem
		{
		public Int32 Width { get; }
		public Int32 Height { get; }

		public override Int32 Size => Width * Height;

		protected override Int32 DataOffset => base.DataOffset + 4;

		public PackImageItem(PackFile pack, Int32 offset, Int32 width, Int32 height)
			: base(pack, offset, PackItemType.Image)
			{
			Width = width;
			Height = height;
			}
		}
	}
