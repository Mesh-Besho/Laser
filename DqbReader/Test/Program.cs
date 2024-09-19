using DqbReader.PackFiles;

namespace DqbReader
	{
	internal class Program
		{
		static void Main(string[] args)
			{
			var Directory = "../../../../../OldAssets";

			using (var f = PackFile.Open(Path.Combine(Directory, "Laser.ldt")))
				{
				foreach (var item in f.Contents)
					Console.WriteLine($"{item.Type}, {item.Size}");

				SavePalettes(f, Directory);
				//SaveImages(f, Directory);
				}
			}

		private static void SavePalettes(PackFile f, String outDir)
			{
			var FileIndex = 0;

			foreach(var palette in  f.Palettes)
				{
				var OutputFile = Path.Combine(outDir, $"Palette{FileIndex:00}.pal");
				palette.SaveRaw(OutputFile);

				FileIndex++;
				}
			}

		private static void SaveImages(PackFile f, String outDir)
			{
			var Palettes = ReadPalettes(f);
			var FileIndex = 0;

			foreach (var img in f.Images)
				{
				for (var pi = 0; pi < Palettes.Length; pi++)
					{
					var OutputFile = Path.Combine(outDir, $"Image{FileIndex:00}-{pi:00}.png");
					img.SavePng(OutputFile, Palettes[pi]);
					}

				FileIndex++;
				}
			}

		private static DqbPalette[] ReadPalettes(PackFile pack)
			{
			return pack.Contents
				.OfType<PackPaletteItem>()
				.Select(p => p.GetValue())
				.ToArray();
			}
		}
	}
