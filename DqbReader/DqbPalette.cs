using DqbReader.PackFiles;

namespace DqbReader
	{
	public class DqbPalette
		{
		public Rgb18[] Colors { get; }

		public DqbPalette()
			{
			Colors = Enumerable.Repeat(new Rgb18(), 256).ToArray();
			}

		public DqbPalette(Rgb18[] colors)
			{
			if (colors == null || colors.Length != 256)
				throw new ArgumentOutOfRangeException(nameof(colors));

			Colors = colors;
			}

		public DqbPalette(PackPaletteItem pack)
			: this(pack.ReadData()) { }

		public DqbPalette(Byte[] data)
			{
			if (data == null)
				throw new ArgumentNullException(nameof(data));

			if (data.Length != 768)
				throw new ArgumentException("Palette data must be exactly 768 bytes");

			Colors = new Rgb18[256];

			for (var i = 0; i < 256; i++)
				{
				var R = data[i * 3];
				var G = data[(i * 3) + 1];
				var B = data[(i * 3) + 2];
				Colors[i] = new Rgb18(R, G, B);
				}
			}

		/// <summary>
		/// Finds the 'best' color in the palette for the given RGB values.
		/// </summary>
		/// <param name="r">Red value from 0 to 63.</param>
		/// <param name="g">Green value from 0 to 63.</param>
		/// <param name="b">Blue value from 0 to 63.</param>
		/// <returns>Best color match.</returns>
		/// <remarks>Ported from DirectQB 'DQBFindCol' function assembly source, PALETTE.ASM.</remarks>
		public Int32 FindColorIndex(Byte r, Byte g, Byte b)
			{
			var BestR = 64;
			var BestB = 64;
			var BestG = 64;
			var BestIndex = 0;
			var TryIndex = 0;

			while (TryIndex < 256)
				{
				var TryR = (Int32)Colors[TryIndex].R;
				var TryG = (Int32)Colors[TryIndex].G;
				var TryB = (Int32)Colors[TryIndex].B;

				TryR -= r;
				TryG -= g;
				TryB -= b;

				if (TryR < 0) TryR = 0 - TryR;
				if (TryG < 0) TryG = 0 - TryG;
				if (TryB < 0) TryB = 0 - TryB;

				if (TryG <= BestG && TryB <= BestB && TryR <= BestR)
					{
					BestG = TryG;
					BestB = TryB;
					BestR = TryR;
					BestIndex = TryIndex;
					}

				TryIndex++;
				}

			return BestIndex;
			}

		/// <summary>
		/// Finds the 'best' color in the palette for the given RGB values.
		/// </summary>
		/// <param name="r">Red value from 0 to 63.</param>
		/// <param name="g">Green value from 0 to 63.</param>
		/// <param name="b">Blue value from 0 to 63.</param>
		/// <returns>Best color match.</returns>
		/// <remarks>Ported from DirectQB 'DQBFindCol' function assembly source, PALETTE.ASM.</remarks>
		public Rgb18 FindColor(Byte r, Byte g, Byte b) => Colors[FindColorIndex(r, g, b)];
		}
	}
