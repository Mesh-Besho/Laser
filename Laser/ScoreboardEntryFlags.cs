using System;

namespace Laser
	{
	[Flags]
	public enum ScoreboardEntryFlags : UInt16
		{
		None = 0,
		CompletedGame = 1 << 0,
		Died = 1 << 1
		}
	}
