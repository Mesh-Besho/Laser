using DqbReader.PackFiles;

namespace DqbReader
	{
	internal class Program
		{
		static void Main(string[] args)
			{
			var Directory = "../../../../../OldAssets";
			/*
			using (var f = Pack.Open(Path.Combine(Directory, "Laser.ldt")))
				{
				foreach (var item in f.Contents)
					Console.WriteLine($"{item.Type}, {item.Size}");

				var Palettes = ReadPalettes(f);

				var FileIndex = 0;

				foreach (var img in f.Contents.OfType<ImageItem>())
					{
					for (var pi = 0; pi < Palettes.Length; pi++)
						{
						var OutputFile = Path.Combine(Directory, $"Output{FileIndex:00}-{pi:00}.{img.PreferredExtension}");
						img.SaveConverted(OutputFile, Palettes[pi]);
						}

					FileIndex++;
					}
				}
			*/

			var Font = new DqbFont(Path.Combine(Directory, "HiTech.fnt"));

			Font.RenderConsole('H');
			Font.RenderConsole('i');
			Font.RenderConsole('!');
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
