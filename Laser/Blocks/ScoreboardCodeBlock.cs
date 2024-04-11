using Microsoft.Xna.Framework;
using Laser.Entities;

namespace Laser
	{
	internal class ScoreboardCodeBlock : EntitiesCodeBlock
		{
		public ScoreboardCodeBlock(LaserGame game)
			: base(game)
			{
			AddEntity(new BouncingFuzzEntity(this));

			var Y = 34;

			foreach (var entry in game.Scoreboard.Entries)
				{
				AddEntity(new TextEntity(this, entry.Name, 60, Y, game.GameFont, 15));
				AddEntity(new TextEntity(this, entry.Score.ToString(), 198, Y, game.GameFont, 15));

				Y += 14;
				}
			}

		internal override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			if (Game.Input.IsPressingProverbialAnyKey)
				Finish();
			}
		}
	}
