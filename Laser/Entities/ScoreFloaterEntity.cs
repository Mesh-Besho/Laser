using System;
using Laser.Helpers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser.Entities
	{
	internal class ScoreFloaterEntity : LevelEntity
		{
		private SpriteFont _Font;
		private String _Text;

		public ScoreFloaterEntity(LevelCodeBlock level, Int32 score, Vector2 position)
			: base(level)
			{
			_Text = score.ToString();
			_Font = level.Game.GameFont;

			var Size = _Font.MeasureString(_Text);

			Position = new Vector2(position.X - Size.X / 2f, position.Y);
			DrawZ = LevelCodeBlock.LayerExplosion;
			}

		internal override void Update(GameTime gameTime)
			{
			if (FrameCount >= 23)
				{
				Finish();
				return;
				}

			Position = new Vector2(Position.X, Position.Y - 2);

			base.Update(gameTime);
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			spriteBatch.DrawString(_Font, _Text, Position, ColorHelper.GetVgaColor(32 + FrameCount));
			}
		}
	}