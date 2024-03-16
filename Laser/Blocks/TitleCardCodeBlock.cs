using System;

namespace Laser
	{
	internal class TitleCardCodeBlock : StarfieldBitmapCodeBlock
		{
		public TitleCardCodeBlock(LaserGame game, Int32 level)
			: base(game, GetTextureName(level))
			{
			WaitForInput = true;
			}

		private static String GetTextureName(Int32 level)
			{
			return $"Levels\\L{level}title";
			}
		}
	}