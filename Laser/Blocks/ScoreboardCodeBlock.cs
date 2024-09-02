using System;
using Microsoft.Xna.Framework;
using MeshBesho.MonoQB.Blocks;
using Laser.Entities;

namespace Laser
	{
	internal class ScoreboardCodeBlock : EntitiesCodeBlock
		{
		public new LaserGame Game => (LaserGame)base.Game;

		private readonly TimeSpan? _AutoFinish;
		private Double _ElapsedSeconds;

		public ScoreboardCodeBlock(LaserGame game, TimeSpan? autoFinish = null)
			: base(game)
			{
			_AutoFinish = autoFinish;

			AddEntity(new BouncingFuzzEntity(this));

			var Y = 34;

			foreach (var entry in game.Scoreboard.Entries)
				{
				AddEntity(new TextEntity(this, entry.Name, 60, Y, game.GameFont, 15));
				AddEntity(new TextEntity(this, entry.Score.ToString(), 198, Y, game.GameFont, 15));

				if (!Game.Options.IsStrictClassicMode)
					AddEntity(new TextEntity(this, FormatFlags(entry.Flags), 175, Y, game.GameFont, 15));

				Y += 14;
				}
			}

		private String FormatFlags(ScoreboardEntryFlags flags)
			{
			if (flags.HasFlag(ScoreboardEntryFlags.CompletedGame))
				return ":)";

			if (flags.HasFlag(ScoreboardEntryFlags.Died))
				return "X(";

			return String.Empty;
			}

		protected override void OnStart()
			{
			base.OnStart();

			// Start scoreboard music, unless we were launched as 'idle' content from the main menu
			if (_AutoFinish == null)
				Game.MusicManager.Play("ScoreboardMusic");
			}

		protected override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			_ElapsedSeconds += gameTime.ElapsedGameTime.TotalSeconds;

			if (_AutoFinish.HasValue && _ElapsedSeconds > _AutoFinish.Value.TotalSeconds)
				Finish();

			else if (Game.Input.IsPressingProverbialAnyKey)
				{
				if (IsChild)
					FinishQueue(true);

				else
					Finish();
				}
			}
		}
	}
