using System;

namespace Laser
	{
	public class NewLaserLevelInstruction : LevelInstruction
		{
		public const String CommandString = "NEWLASER";

		public Int32 Offset { get; }

		public LaserType Type { get; }

		public NewLaserLevelInstruction(Int32 offset, LaserType type)
			{
			Offset = offset;
			Type = type;
			}
		}
	}
