using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MeshBesho.MonoQB.Entities;
using MeshBesho.MonoQB.Graphics;

namespace Laser.Entities
	{
	internal class MouseCrosshairEntity : Entity
		{
		private readonly LevelCodeBlock _Level;
		private readonly Sprite _Sprite;
		private Int32 _ColorIndex = 16;
		private Int32 _ColorIndexDirection = 1;
		private Vector2 _Position;

		public MouseCrosshairEntity(LevelCodeBlock level)
			: base(level)
			{
			_Level = level;
			_Sprite = new Sprite(Manager.Content.Load<Texture2D>("CursorCrosshair"));
			_Sprite.SetOriginCenter();
			}

		protected override void Update(GameTime gameTime)
			{
			_Position = _Level.Game.MousePosition;

			_ColorIndex += _ColorIndexDirection;

			if (_ColorIndex == 30)
				_ColorIndexDirection = -1;

			else if (_ColorIndex == 16)
				_ColorIndexDirection = 1;
			}

		public override Int32 DrawZ => LevelCodeBlock.LayerMouse;

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			var Color = Helpers.ColorHelper.GetVgaColor(_ColorIndex);

			if (_Level.Game.Options.IsMouseCursorEnabled)
				spriteBatch.Draw(_Sprite, 0, _Position, Color);

			if (_Level.Game.Options.IsMouseCrosshairEnabled)
				{
				spriteBatch.DrawLine(_Level.Game.Pen, new Vector2(_Position.X, 0), new Vector2(_Position.X, 199), Color);
				spriteBatch.DrawLine(_Level.Game.Pen, new Vector2(0, _Position.Y), new Vector2(319, _Position.Y), Color);
				}
			}
		}
	}
