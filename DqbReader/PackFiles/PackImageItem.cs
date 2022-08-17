using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace DqbReader.PackFiles
	{
	public class PackImageItem : PackItem
		{
		public Int32 Width { get; }
		public Int32 Height { get; }

		public override Int32 Size => Width * Height;

		public override String PreferredExtension => "png";

		protected override Int32 DataOffset => base.DataOffset + 4;

		public PackImageItem(PackFile pack, Int32 offset, Int32 width, Int32 height)
			: base(pack, offset, PackItemType.Image)
			{
			Width = width;
			Height = height;
			}

		public override Boolean CanConvert => true;

		public override void SaveConverted(String outputFile)
			{
			var OutputData = ReadData();

			var Img = new Image<A8>(Width, Height);

			Img.ProcessPixelRows(p =>
				{
				for (var y = 0; y < Height; y++)
					{
					var r = p.GetRowSpan(y);

					for (var x = 0; x < Width; x++)
						r[x] = new A8(OutputData[y * Width + x]);
					}
				});

			Img.Save(outputFile);
			}

		public void SaveConverted(String outputFile, DqbPalette palette)
			{
			var OutputData = ReadData();

			var Img = new Image<Rgba32>(Width, Height);

			Img.ProcessPixelRows(p =>
				{
				for (var y = 0; y < Height; y++)
					{
					var r = p.GetRowSpan(y);

					for (var x = 0; x < Width; x++)
						{
						var v = OutputData[y * Width + x];

						if (v == 0)
							r[x] = new Rgba32();

						else
							{
							var P = palette.Colors[v];
							var V = new Rgba32();
							V.FromRgb24(P);
							r[x] = V;
							}
						}
					}
				});

			Img.Save(outputFile);
			}
		}
	}
