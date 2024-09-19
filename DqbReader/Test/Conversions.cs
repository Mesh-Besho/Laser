using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp;
using DqbReader.PackFiles;

namespace DqbReader
	{
	public static class Conversions
		{
		public static Rgb24 ToRgba24(this Rgb18 rgb) { unchecked { return new Rgb24((Byte)(rgb.R * 4), (Byte)(rgb.G * 4), (Byte)(rgb.B * 4)); } }

		public static Rgba32 ToRgba32(this Rgb18 rgb) { unchecked { return new Rgba32((Byte)(rgb.R * 4), (Byte)(rgb.G * 4), (Byte)(rgb.B * 4)); } }

		#region Image

		public static void SavePng(this PackImageItem item, String outputFile)
			{
			var OutputData = item.ReadData();

			var Img = new Image<A8>(item.Width, item.Height);

			Img.ProcessPixelRows(p =>
				{
				for (var y = 0; y < item.Height; y++)
					{
					var r = p.GetRowSpan(y);

					for (var x = 0; x < item.Width; x++)
						r[x] = new A8(OutputData[(y * item.Width) + x]);
					}
				});

			Img.Save(outputFile, new SixLabors.ImageSharp.Formats.Png.PngEncoder());
			}

		public static void SavePng(this PackImageItem item, String outputFile, DqbPalette palette, Boolean zeroTransparent = true)
			{
			var OutputData = item.ReadData();

			var Img = new Image<Rgba32>(item.Width, item.Height);

			Img.ProcessPixelRows(p =>
				{
				for (var y = 0; y < item.Height; y++)
					{
					var r = p.GetRowSpan(y);

					for (var x = 0; x < item.Width; x++)
						{
						var v = OutputData[(y * item.Width) + x];

						// Treat index 0 as transparent
						if (v == 0 && zeroTransparent)
							r[x] = new Rgba32();

						else
							r[x] = palette.Colors[v].ToRgba32();
						}
					}
				});

			Img.Save(outputFile, new SixLabors.ImageSharp.Formats.Png.PngEncoder());
			}

		#endregion
		}
	}
