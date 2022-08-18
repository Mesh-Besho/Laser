using DqbReader;
using Microsoft.Xna.Framework;
using System;
using System.Linq;

namespace Laser.Helpers
	{
	internal static class ColorHelper
		{
		private static Color[] _CgaColors;
		private static Color[] _VgaColors;
		
		internal static Color GetCgaColor(Int32 color) => _CgaColors[color];

		internal static Color GetVgaColor(Int32 color) => _VgaColors[color];

		internal static void Initialize(DqbPalette vgaPalette)
			{
			_CgaColors = new[]
				{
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
				};

			_VgaColors = vgaPalette.Colors
				.Select(c => new Color(c.R, c.G, c.B))
				.ToArray();
			}
		}
	}