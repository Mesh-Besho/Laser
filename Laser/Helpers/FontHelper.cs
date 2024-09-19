using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using DqbReader;
using MeshBesho.MonoQB.Storage;

namespace Laser
	{
	internal static class FontHelper
		{
		public static SpriteFont LoadDqbFont(GraphicsDevice device, String filePath, Boolean bold = false, Boolean italic = false)
			{
			var File = new DqbFont(filePath);
			return LoadDqbFont(device, File, bold: bold, italic: italic);
			}

		public static SpriteFont LoadDqbFont(GraphicsDevice device, StorageFile file, Boolean bold = false, Boolean italic = false)
			{
			var File = new DqbFont(file.ReadAll());
			return LoadDqbFont(device, File, bold: bold, italic: italic);
			}

		public static SpriteFont LoadDqbFont(GraphicsDevice device, Byte[] data, Boolean bold = false, Boolean italic = false)
			{
			var File = new DqbFont(data);
			return LoadDqbFont(device, File, bold: bold, italic: italic);
			}

		private static SpriteFont LoadDqbFont(GraphicsDevice device, DqbFont file, Boolean bold = false, Boolean italic = false)
			{
			if (italic)
				file = file.CreateItalic();

			if (bold)
				file = file.CreateBold();

			var Pixels = new Color[128 * 128];
			var Characters = new List<Char>();
			var Bounds = new List<Rectangle>();
			var Cropping = new List<Rectangle>();
			var Kerning = new List<Vector3>();

			for (var i = 0; i < 256; i++)
				{
				var SlotX = i % 16;
				var SlotY = i / 16;

				var Glyph = file.Glyphs[i];
				var Width = file.Widths[i];

				for (var y = 0; y < file.Height; y++)
					for (var x = 0; x < Width; x++)
						{
						var Yes = (Glyph[y] & (Byte)(1 << (7 - x))) > 0;
						var Px = (SlotX * 8) + x;
						var Py = (SlotY * 8) + y;
						var O = (Py * 128) + Px;
						Pixels[O] = Yes ? Color.White : Color.Transparent;

#if DEBUG && FALSE
						Console.WriteLine($"Char {i}:   Grid: {SlotX},{SlotY}   Pixel: {Px},{Py} ({O}) = {Yes}");
#endif
						}

				Characters.Add((Char)i);
				Bounds.Add(new Rectangle(SlotX * 8, SlotY * 8, Width, file.Height));
				Cropping.Add(new Rectangle());
				Kerning.Add(new Vector3(0, Width, 0));
				}

			var Tex = new Texture2D(device, 128, 128);
			Tex.SetData(Pixels);

#if DEBUG && FALSE
			using (var f = System.IO.File.OpenWrite(filePath + ".png"))
				Tex.SaveAsPng(f, 128, 128);
#endif

			return new SpriteFont(Tex, Bounds, Cropping, Characters, 8, 0, Kerning, '?');
			}

		public static SpriteFont LoadFonFont(GraphicsDevice device, String filePath, Boolean bold = false, Boolean italic = false)
			{
			var File = new FonFont(filePath);
			return LoadDqbFont(device, File.ToDqbFont(), bold, italic);
			}

		public static SpriteFont LoadFonFont(GraphicsDevice device, Byte[] data, Boolean bold = false, Boolean italic = false)
			{
			var File = new FonFont(data);
			return LoadDqbFont(device, File.ToDqbFont(), bold, italic);
			}
		}
	}
