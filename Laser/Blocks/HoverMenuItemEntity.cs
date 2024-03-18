using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Laser.Entities;
using Laser.Input;

namespace Laser
	{
	internal class HoverMenuItemEntity : Entity
		{
		private readonly MainMenuCodeBlock _Menu;
		private readonly Vector2 _Position;
		private readonly Rectangle _Bounds;
		private readonly Sprite _Sprite;
		private readonly Action _Callback;

		private Boolean _IsHovered;

		public HoverMenuItemEntity(MainMenuCodeBlock menu, Vector2 position, Sprite sprite, Action callback)
			: base(menu)
			{
			_Menu = menu;
			_Position = position;
			_Sprite = sprite;
			_Callback = callback;

			_Bounds = new Rectangle((Int32)position.X, (Int32)position.Y, (Int32)sprite.Size.X, (Int32)sprite.Size.Y);
			}

		internal override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			_IsHovered = _Bounds.Contains(_Menu.Game.MousePosition);

			if (_IsHovered && _Menu.Game.Input.GetButton(MouseButtons.Primary).State == ButtonState.Pressing)
				_Callback();
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			spriteBatch.Draw(_Sprite, _IsHovered ? 1 : 0, _Position, Color.White);
			}
		}
	}