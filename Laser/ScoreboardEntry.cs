using System;

namespace Laser
	{
	public class ScoreboardEntry
		{
		public ScoreboardEntry(String name, Int32 score)
			{
			Name = name;
			Score = score;
			}

		public String Name { get; }
		public Int32 Score { get; }
		}
	}
