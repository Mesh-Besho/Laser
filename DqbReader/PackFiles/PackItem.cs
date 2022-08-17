namespace DqbReader.PackFiles
	{
	public abstract class PackItem
		{
		public PackFile Pack { get; }
		public PackItemType Type { get; }

		private Int32 _Offset;

		protected virtual Int32 DataOffset => _Offset + 4;

		public virtual String PreferredExtension => "dat";

		public virtual Int32 Size => 0;

		internal PackItem(PackFile pack, Int32 offset, PackItemType type)
			{
			Pack = pack;
			Type = type;
			_Offset = offset;
			}

		public Byte[] ReadData() => Pack.ReadItemData(this, DataOffset, Size);

		public void SaveRaw(String outputFile)
			{
			var OutputData = ReadData();
			File.WriteAllBytes(outputFile, OutputData);
			}

		public virtual Boolean CanConvert => false;

		public virtual void SaveConverted(String outputFile)
			{
			throw new NotSupportedException();
			}
		}
	}
