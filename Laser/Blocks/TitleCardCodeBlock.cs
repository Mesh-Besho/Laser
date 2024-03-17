using System;

namespace Laser
	{
	internal class TitleCardCodeBlock : StarfieldBitmapCodeBlock
		{
		public Int32 LevelNumber { get; }

		public TitleCardCodeBlock(LaserGame game, Int32 level)
			: base(game, GetTextureName(level))
			{
			LevelNumber = level;
			WaitForInput = true;
			}

		private static String GetTextureName(Int32 level)
			{
			return $"Levels\\L{level}title";
			}

		public override string ToString() => $"TitleCard({LevelNumber})";
		}
	}