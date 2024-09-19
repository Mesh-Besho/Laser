using System;
using System.Linq;
using Microsoft.Xna.Framework;
using DqbReader;
using MeshBesho.MonoQB.Storage;

namespace Laser.Helpers
	{
	internal static class ColorHelper
		{
		private static Color[] _CgaColors;
		private static Color[] _VgaColors;

		internal static DqbPalette LoadDqbPalette(StorageFile file) => new DqbPalette(file.ReadAll());

		internal static Color GetCgaColor(Int32 color) => _CgaColors[color];

		internal static Color GetVgaColor(Int32 color) => _VgaColors[color];

		internal static Color GetPaletteColor(DqbPalette palette, Int32 index) => ToColor(palette.Colors[index]);

		public static Color ToColor(Rgb18 color) => new Color(color.R * 4, color.G * 4, color.B * 4);

		internal static Color[] LaserChargeColorsRed { get; private set; }
		internal static Color[] LaserChargeColorsBlue { get; private set; }
		internal static Color[] LaserChargeColorsGreen { get; private set; }

		internal static void Initialize(DqbPalette vgaPalette)
			{
			_CgaColors =
				[
				new Color(0x00, 0x00, 0x00), // 00
				new Color(0x00, 0x00, 0xAA), // 01
				new Color(0x00, 0xAA, 0x00), // 02
				new Color(0x00, 0xAA, 0xAA), // 03
				new Color(0xAA, 0x00, 0x00), // 04
				new Color(0xAA, 0x00, 0xAA), // 05
				new Color(0xAA, 0xAA, 0x00), // 06
				new Color(0xAA, 0xAA, 0xAA), // 07
				new Color(0x55, 0x55, 0x55), // 08
				new Color(0x55, 0x55, 0xFF), // 09
				new Color(0x55, 0xFF, 0x55), // 10
				new Color(0x55, 0xFF, 0xFF), // 11
				new Color(0xFF, 0x55, 0x55), // 12
				new Color(0xFF, 0x55, 0xFF), // 13
				new Color(0xFF, 0xFF, 0x55), // 14
				new Color(0xFF, 0xFF, 0xFF)  // 15
				];

			_VgaColors = vgaPalette.Colors
				.Select(ToColor)
				.ToArray();

			LaserChargeColorsRed = new Color[150];
			LaserChargeColorsBlue = new Color[150];
			LaserChargeColorsGreen = new Color[150];

			for (var n = 0; n < 150; n++)
				{
				var m = n;
				if (m >= 60) m = 63;

				LaserChargeColorsRed[n] = DqbFindCol(m, 0, 0);
				LaserChargeColorsBlue[n] = DqbFindCol(0, 0, m);
				LaserChargeColorsGreen[n] = DqbFindCol(0, m, 0);
				}
			}

		/// <summary>
		/// Finds the 'best' color in the VGA palette for the given RGB values.
		/// </summary>
		/// <param name="r">Red value from 0 to 63.</param>
		/// <param name="g">Green value from 0 to 63.</param>
		/// <param name="b">Blue value from 0 to 63.</param>
		/// <returns>Best color match.</returns>
		/// <remarks>Ported from DirectQB assembly source, PALETTE.ASM.</remarks>
		public static Color DqbFindCol(Int32 r, Int32 g, Int32 b)
			{
			var BestR = 64;
			var BestB = 64;
			var BestG = 64;
			var BestIndex = 0;
			var TryIndex = 0;

			while (TryIndex < 256)
				{
				var TryR = _VgaColors[TryIndex].R / 4;
				var TryG = _VgaColors[TryIndex].G / 4;
				var TryB = _VgaColors[TryIndex].B / 4;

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

			return GetVgaColor(BestIndex);
			}
		}
	}
