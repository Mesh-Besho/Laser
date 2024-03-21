using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Laser.Entities;
using Laser.Helpers;

namespace Laser
	{
	internal class TextEntity : Entity
		{
		private readonly String _Text;
		private readonly Vector2 _Position;
		private readonly SpriteFont _Font;
		private readonly Color _Color;

		public Rectangle Bounds { get; }
		
		public Boolean IsFinished { get; private set; }

		public TextEntity(IEntityManager manager, String text, Int32 x, Int32 y, SpriteFont font, Int32 vgaColor)
			: this(manager, text, new Vector2(x, y), font, ColorHelper.GetVgaColor(vgaColor)) { }

		public TextEntity(IEntityManager manager, String text, Vector2 position, SpriteFont font, Int32 vgaColor)
			: this(manager, text, position, font, ColorHelper.GetVgaColor(vgaColor)) { }

		public TextEntity(IEntityManager manager, String text, Int32 x, Int32 y, SpriteFont font, Color color)
			: this(manager, text, new Vector2(x, y), font, color) { }

		public TextEntity(IEntityManager manager, String text, Vector2 position, SpriteFont font, Color color)
			: base(manager)
			{
			_Text = text;
			_Position = position;
			_Font = font;
			_Color = color;

			var Size = font.MeasureString(text);
			Bounds = new Rectangle((Int32)position.X, (Int32)position.Y, (Int32)Size.X, (Int32)Size.Y);
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			spriteBatch.DrawString(_Font, _Text, _Position, _Color);
			}
		}
	}
