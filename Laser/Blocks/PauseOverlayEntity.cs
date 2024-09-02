using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Laser.Helpers;

using MouseButtons = MeshBesho.MonoQB.Input.MouseButtons;

namespace Laser
	{
	internal class PauseOverlayEntity : OverlayEntity
		{
		private LevelCodeBlock _Level;
		private Rectangle _YesBounds;
		private Rectangle _NoBounds;

		public PauseOverlayEntity(LevelCodeBlock level)
			: base(level)
			{
			_Level = level;

			var YesSize = Game.GameFont.MeasureString("Yes");
			_YesBounds = new Rectangle(120 - 4, 100 - 2, (Int32)YesSize.X + 8, (Int32)YesSize.Y + 4);

			var NoSize = Game.GameFont.MeasureString("No");
			_NoBounds = new Rectangle(167 - 4, 100 - 2, (Int32)NoSize.X + 8, (Int32)NoSize.Y + 4);
			}

		protected override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			if (Manager.Game.Input.GetButton(MouseButtons.Primary).IsPressing)
				{
				var MousePosition = Game.MousePosition;

				if (_YesBounds.Contains(MousePosition))
					{
					Finish();
					_Level.Quit();
					return;
					}

				if (_NoBounds.Contains(MousePosition))
					{
					Finish();
					_Level.Unpause();
					return;
					}
				}
			}

		public override Int32 DrawZ => LevelCodeBlock.LayerPauseOverlay;

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			base.Draw(graphicsDevice, spriteBatch);
			spriteBatch.DrawString(Game.GameFont, "Quit Game?", new Vector2(114, 86), ColorHelper.GetCgaColor(15));
			spriteBatch.DrawString(Game.GameFont, "Yes", new Vector2(120, 100), ColorHelper.GetCgaColor(15));
			spriteBatch.DrawString(Game.GameFont, "No", new Vector2(167, 100), ColorHelper.GetCgaColor(15));
			}
		}
	}
