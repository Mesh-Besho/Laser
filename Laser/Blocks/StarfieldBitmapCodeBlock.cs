using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MeshBesho.MonoQB.Graphics;

namespace Laser
	{
	internal class StarfieldBitmapCodeBlock : BitmapCodeBlock
		{
		private Vector2[] _LightStars;
		private Vector2[] _DarkStars;

		public StarfieldBitmapCodeBlock(LaserGame game, String bitmapName)
			: base(game, bitmapName)
			{
			_LightStars = new Vector2[100];
			_DarkStars = new Vector2[_LightStars.Length];

			for (var starIndex = 0; starIndex < _LightStars.Length; starIndex++)
				{
				_LightStars[starIndex] = new Vector2(LaserGame.Chaos.Next(320), LaserGame.Chaos.Next(200));
				_DarkStars[starIndex] = new Vector2(LaserGame.Chaos.Next(320), LaserGame.Chaos.Next(200));
				}
			}

		protected override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			UpdateStars(_LightStars, 2);
			UpdateStars(_DarkStars, 1);
			}

		private void UpdateStars(Vector2[] stars, Int32 movement)
			{
			for (var starIndex = 0; starIndex < stars.Length; starIndex++)
				{
				var X = stars[starIndex].X;

				if ((X -= movement) < 0)
					X = 320 - 1;

				stars[starIndex] = new Vector2(X, stars[starIndex].Y);
				}
			}

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime, Color blend)
			{
			for (var starIndex = 0; starIndex < _DarkStars.Length; starIndex++)
				spriteBatch.DrawPixel(Game.Pen, _DarkStars[starIndex], blend * 0.5f);
 
			for (var starIndex = 0; starIndex < _LightStars.Length; starIndex++)
				spriteBatch.DrawPixel(Game.Pen, _LightStars[starIndex], blend);

			base.Draw(graphicsDevice, spriteBatch, gameTime, blend);
			}
		}
	}
