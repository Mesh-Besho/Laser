using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Laser.Entities;
using Laser.Helpers;

namespace Laser
	{
	internal class TextEntity : Entity
		{
		public const Int32 Center = -1;

		public String Text => _Text;

		private readonly String _Text;
		private readonly Vector2 _Position;
		private readonly SpriteFont _Font;
		private readonly Color _Color;
		private readonly Boolean _Effect3D;

		public Rectangle Bounds { get; }

		public TextEntity(IEntityManager manager, String text, Int32 x, Int32 y, SpriteFont font, Int32 vgaColor, Boolean effect3D = false)
			: this(manager, text, new Vector2(x, y), font, ColorHelper.GetVgaColor(vgaColor), effect3D) { }

		public TextEntity(IEntityManager manager, String text, Vector2 position, SpriteFont font, Int32 vgaColor, Boolean effect3D = false)
			: this(manager, text, position, font, ColorHelper.GetVgaColor(vgaColor), effect3D) { }

		public TextEntity(IEntityManager manager, String text, Int32 x, Int32 y, SpriteFont font, Color color, Boolean effect3D = false)
			: this(manager, text, new Vector2(x, y), font, color, effect3D) { }

		public TextEntity(IEntityManager manager, String text, Vector2 position, SpriteFont font, Color color, Boolean effect3D = false)
			: base(manager)
			{
			DrawZ = LevelCodeBlock.LayerText;

			_Text = text;
			_Position = position;
			_Font = font;
			_Color = color;
			_Effect3D = effect3D;

			var Size = font.MeasureString(text);

			if (_Position.X == Center)
				_Position.X = (Int32)((320f / 2f) - (Size.X / 2f));

			if (_Position.Y == Center)
				_Position.Y = (Int32)((200f / 2f) - (Size.Y / 2f));

			Bounds = new Rectangle((Int32)position.X, (Int32)position.Y, (Int32)Size.X, (Int32)Size.Y);
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			if (_Effect3D)
				spriteBatch.DrawString3D(_Font, _Text, (Int32)_Position.X, (Int32)_Position.Y, _Color);

			else
				spriteBatch.DrawString(_Font, _Text, _Position, _Color);
			}
		}
	}
