using System;

namespace Laser
	{
	public class PauseLevelInstruction : LevelInstruction
		{
		public const String CommandString = "PAUSE";

		public Int32 Units { get; }

		public PauseLevelInstruction(Int32 units)
			{
			Units = units;
			}
		}
	}
