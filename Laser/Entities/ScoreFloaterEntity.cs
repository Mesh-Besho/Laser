using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Laser.Helpers;

namespace Laser.Entities
	{
	internal class ScoreFloaterEntity : LevelEntity
		{
		public LaserGame Game => (LaserGame)Manager.Game;

		private SpriteFont _Font;
		private String _Text;

		public ScoreFloaterEntity(LevelCodeBlock level, Int32 score, Vector2 position)
			: base(level)
			{
			_Text = score.ToString();
			_Font = level.Game.GameFont;

			var Size = _Font.MeasureString(_Text);

			Position = new Vector2(position.X - Size.X / 2f, position.Y);
			}

		protected override void Update(GameTime gameTime)
			{
			Position = new Vector2(Position.X, Position.Y - 2);

			base.Update(gameTime);
			}

		public override Int32 DrawZ => LevelCodeBlock.LayerExplosion;

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			// Classic just starts at 32 and kept incrementing color index which causes some abrupt changes.
			// Fix makes it loop around the second (brighter) 'rainbow strip' in the VGA palette instead.

			var ColorIndex = Game.Options.IsStrictClassicMode ? Math.Max(FrameCount, 200) : FrameCount % 23;
			var ColorOffset = Game.Options.IsStrictClassicMode ? 32 : 56;

			spriteBatch.DrawString(_Font, _Text, Position, ColorHelper.GetVgaColor(ColorOffset + ColorIndex));
			}
		}
	}