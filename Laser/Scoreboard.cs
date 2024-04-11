using System;
using Laser.Entities;

namespace Laser
	{
	public class Scoreboard
		{
		public ScoreboardEntry[] Entries { get; private set; }

		internal void Load()
			{
			Entries = CreateDefaults();
			}

		private ScoreboardEntry[] CreateDefaults()
			{
			return
				[
				new ScoreboardEntry("Mr Nobody",500000 ),
				new ScoreboardEntry("Mr Nobody",250000 ),
				new ScoreboardEntry("Mr Nobody",100000 ),
				new ScoreboardEntry("Mr Nobody",75000 ),
				new ScoreboardEntry("Mr Nobody",50000 ),
				new ScoreboardEntry("Mr Nobody",25000 ),
				new ScoreboardEntry("Mr Nobody",10000 ),
				new ScoreboardEntry("Mr Nobody",7500 ),
				new ScoreboardEntry("Mr Nobody",5000 ),
				new ScoreboardEntry("Mr Nobody",1000 ),
				];
			}

		internal void SubmitScore(SessionPlayer player, String name)
			{
			throw new NotImplementedException();
			}
		}
	}
