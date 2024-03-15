using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser.Entities
	{
	internal class MouseCrosshairEntity : Entity
		{
		private readonly LevelCodeBlock _Level;
		private readonly Sprite _Sprite;
		private Int32 _ColorIndex = 16;
		private Int32 _ColorIndexDirection = 1;

		public MouseCrosshairEntity(LevelCodeBlock level)
			: base(level)
			{
			DrawZ = LevelCodeBlock.LayerMouse;

			_Level = level;
			_Sprite = new Sprite(Manager.Content.Load<Texture2D>("CursorCrosshair"));
			_Sprite.SetOriginCenter();
			}

		internal override void Update(GameTime gameTime)
			{
			_ColorIndex += _ColorIndexDirection;

			if (_ColorIndex == 30)
				_ColorIndexDirection = -1;

			else if (_ColorIndex == 16)
				_ColorIndexDirection = 1;
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			var Color = Helpers.ColorHelper.GetVgaColor(_ColorIndex);
			var Position = _Level.Game.MousePosition;

			if (_Level.Game.Options.IsMouseCursorEnabled)
				spriteBatch.Draw(_Sprite, 0, Position, Color);

			if (_Level.Game.Options.IsMouseCrosshairEnabled)
				{
				spriteBatch.DrawLine(new Vector2(Position.X, 0), new Vector2(Position.X, 200), Color);
				spriteBatch.DrawLine(new Vector2(0, Position.Y), new Vector2(320, Position.Y), Color);
				}
			}
		}
	}
