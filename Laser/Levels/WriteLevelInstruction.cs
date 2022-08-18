using System;

namespace Laser
	{
	public class WriteLevelInstruction : LevelInstruction
		{
		public const String CommandString = "WRITE";

		public Int32 Duration { get; }

		public Int32 Color { get; }

		public String Text { get; }

		public WriteLevelInstruction(Int32 duration, String text, Int32 color)
			{
			Duration = duration;
			Text = text;
			Color = color;
			}
		}
	}
