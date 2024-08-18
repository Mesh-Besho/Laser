using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal class WinCodeBlock : EntitiesCodeBlock
		{
		private const Int32 MinimumSeconds = 1;

		private readonly Session _Session;
		private readonly Texture2D _Background;

		private Double _ElapsedSeconds;

		public WinCodeBlock(LaserGame game, Session session)
			: base(game)
			{
			_Session = session;
			_Background = game.Content.Load<Texture2D>("Extracted10");
			}

		protected internal override void OnStart()
			{
			base.OnStart();

			Game.MusicManager.Play("ScoreboardMusic");
			}

		private void OnProceed()
			{
			if (Game.Scoreboard.IsWorthyScore(_Session.LocalPlayer.Score))
				Finish(new HighScoreCodeBlock(Game, _Session));

			else
				Finish(new ScoreboardCodeBlock(Game));
			}

		internal override void Update(GameTime gameTime)
			{
			_ElapsedSeconds += gameTime.ElapsedGameTime.TotalSeconds;

			if (_ElapsedSeconds >= MinimumSeconds && Game.Input.IsPressingProverbialAnyKey)
				{
				OnProceed();
				return;
				}

			base.Update(gameTime);
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
			{
			spriteBatch.Draw(_Background, Vector2.Zero, Color.White);

			base.Draw(graphicsDevice, spriteBatch, gameTime);
			}
		}
	}
