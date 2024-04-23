using System;

namespace Laser
	{
	public class ScoreboardEntry
		{
		/// <summary>
		/// Create a scoreboard entry.
		/// </summary>
		/// <param name="time">Time in UTC.</param>
		/// <param name="name">Name of player.</param>
		/// <param name="score">Score achieved by player.</param>
		/// <param name="flags">Flags indicating facts about play session.</param>
		public ScoreboardEntry(DateTime time, String name, Int64 score, ScoreboardEntryFlags flags = ScoreboardEntryFlags.None)
			{
			Time = time;
			Name = name;
			Score = score;
			Flags = flags;
			}

		/// <summary>
		/// Time in UTC.
		/// </summary>
		public DateTime Time { get; }

		/// <summary>
		/// Name of player.
		/// </summary>
		public String Name { get; }

		/// <summary>
		/// Score achieved by player.
		/// </summary>
		public Int64 Score { get; }

		/// <summary>
		/// Flags indicating facts about play session.
		/// </summary>
		public ScoreboardEntryFlags Flags { get; }

		public override String ToString() => $"{Name}: {Score} @ {Time}, {Flags}";
		}
	}
