using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using MeshBesho.MonoQB.Blocks;
using MeshBesho.MonoQB.Entities;
using MeshBesho.MonoQB.Graphics;
using Laser.Entities;

namespace Laser
	{
	internal class DeathCodeBlock : EntitiesCodeBlock
		{
		private const Double ExplodeSeconds = 1;
		private const Double SwitchBackgroundSeconds = 1.1;
		private const Double FinishSeconds = 4.5;

		public new LaserGame Game => (LaserGame)base.Game;

		private readonly Session _Session;
		private readonly Texture2D _Background1;
		private readonly Texture2D _Background2;
		private readonly SoundEffect _Sound;

		private Double _ElapsedSeconds = 0;

		public DeathCodeBlock(LaserGame game, Session session)
			: base(game)
			{
			_Session = session;

			_Background1 = game.Content.Load<Texture2D>("Extracted05");
			_Background2 = game.Content.Load<Texture2D>("Extracted06");
			_Sound = game.Content.Load<SoundEffect>("Sounds/FireRocket");

			AddEntity(new DelayedActionEntity(this, TimeSpan.FromSeconds(ExplodeSeconds), DoExplode));
			}

		private void OnProceed()
			{
			if (Game.Scoreboard.IsWorthyScore(_Session.LocalPlayer.Score))
				Finish(new HighScoreCodeBlock(Game, _Session));

			else
				Finish(new ScoreboardCodeBlock(Game));
			}

		protected override void Update(GameTime gameTime)
			{
			_ElapsedSeconds += gameTime.ElapsedGameTime.TotalSeconds;

			if (_ElapsedSeconds >= FinishSeconds)
				{
				OnProceed();
				return;
				}

			base.Update(gameTime);
			}

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
			{
			var Background = (_ElapsedSeconds < SwitchBackgroundSeconds) ? _Background1 : _Background2;

			spriteBatch.Draw(Background, Vector2.Zero, Color.White);

			base.Draw(graphicsDevice, spriteBatch, gameTime);
			}

		private void DoExplode(IEntityManager manager)
			{
			var ExplosionTexture = Game.Content.Load<Texture2D>("Extracted04");
			var ExplosionSprite = new Sprite(ExplosionTexture, Vector2.Zero, Vector2.Zero, new Vector2(32, 45), 7);
			ExplosionSprite.SetOriginCenter();

			for (var i = 0; i < 200; i++)
				{
				var RandomX = LaserGame.Chaos.Next(320);
				var RandomY = LaserGame.Chaos.Next(200);

				AddEntity(new SpriteEntity(this, ExplosionSprite, new Vector2(RandomX, RandomY)));
				}

			AddEntity(new SoundEntity(this, _Sound, Game.SoundManager.DefaultChannel));
			}
		}
	}
