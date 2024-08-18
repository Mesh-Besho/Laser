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
			HoldTime = null;
			}

		protected internal override void OnStart()
			{
			base.OnStart();

			Game.MusicManager.Play("TitleMusic", 500);
			}

		private static String GetTextureName(Int32 level)
			{
			return $"Levels\\L{level}Title";
			}

		public override String ToString() => $"TitleCard({LevelNumber})";
		}
	}