using Laser.Levels;
using System;

namespace Laser
	{
	public class MoveLevelInstruction : LevelInstruction
		{
		public const String CommandString = "MOVE";

		public MovementDirection Direction { get; }

		public MoveLevelInstruction(MovementDirection direction)
			{
			Direction = direction;
			}
		}
	}
