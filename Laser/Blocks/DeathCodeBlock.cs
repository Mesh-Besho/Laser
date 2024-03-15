using System;
using Laser.Entities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal class DeathCodeBlock : EntitiesCodeBlock
		{
		private const Double ExplodeSeconds = 1;
		private const Double SwitchBackgroundSeconds = 1.1;
		private const Double FinishSeconds = 4.5;

		private Double _ElapsedSeconds = 0;
		private Texture2D _Background1;
		private Texture2D _Background2;

		public DeathCodeBlock(LaserGame game)
			: base(game)
			{
			_Background1 = game.Content.Load<Texture2D>("Extracted05");
			_Background2 = game.Content.Load<Texture2D>("Extracted06");

			AddEntity(new DelayedActionEntity(this, TimeSpan.FromSeconds(ExplodeSeconds), DoExplode));
			}

		internal override void Update(GameTime gameTime)
			{
			_ElapsedSeconds += gameTime.ElapsedGameTime.TotalSeconds;

			if (_ElapsedSeconds >= FinishSeconds)
				{
				Finish();
				return;
				}

			base.Update(gameTime);
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
			{
			var Background = (_ElapsedSeconds < SwitchBackgroundSeconds) ? _Background1 : _Background2;

			spriteBatch.Draw(Background, Vector2.Zero, Color.White);

			base.Draw(graphicsDevice, spriteBatch, gameTime);
			}

		private void DoExplode(IEntityManager manager)
			{
			var Chaos = new Random();
			var ExplosionTexture = Game.Content.Load<Texture2D>("Extracted04");
			var ExplosionSprite = new Sprite(ExplosionTexture, Vector2.Zero, Vector2.Zero, new Vector2(32, 45), 7);
			ExplosionSprite.SetOriginCenter();

			for (var i = 0; i < 200; i++)
				{
				var RandomX = Chaos.Next(320);
				var RandomY = Chaos.Next(200);

				AddEntity(new SpriteEntity(this, ExplosionSprite, new Vector2(RandomX, RandomY)));
				}
			}
		}
	}
