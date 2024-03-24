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
			Position = new Vector2(Position.X, Position.Y - 2);

			base.Update(gameTime);
			}

		protected override void OnFinish()
			{
			base.OnFinish();
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			// Classic just starts at 32 and kept incrementing color index which causes some abrupt changes.
			// Fix makes it loop around the second (brighter) 'rainbow strip' in the VGA palette instead.

			var ColorIndex = Manager.Game.Options.IsStrictClassicMode ? Math.Max(FrameCount, 200) : FrameCount % 23;
			var ColorOffset = Manager.Game.Options.IsStrictClassicMode ? 32 : 56;

			spriteBatch.DrawString(_Font, _Text, Position, ColorHelper.GetVgaColor(ColorOffset + ColorIndex));
			}
		}
	}