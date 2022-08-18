using System;

namespace Laser
	{
	public class NewTargetLevelInstruction : LevelInstruction
		{
		public const String CommandString = "NEWTARGET";

		public Int32 Offset { get; }

		public TargetType Type { get; }
		
		public Int32 Hitpoints { get; }

		public NewTargetLevelInstruction(Int32 offset, TargetType type, Int32 hitPoints)
			{
			Offset = offset;
			Type = type;
			Hitpoints = hitPoints;
			}
		}
	}
