using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MeshBesho.MonoQB.Entities;
using Laser.Entities;
using Laser.Helpers;

namespace Laser
	{
	internal class ShinyTextEntity : Entity
		{
		private readonly String _Text;
		private readonly Vector2 _Position;
		private readonly SpriteFont _Font;
		private readonly Color _Color;

		public Boolean IsFinished { get; private set; }

		public ShinyTextEntity(IEntityManager manager, String text, Int32 x, Int32 y, SpriteFont font, Int32 vgaColor)
			: this(manager, text, new Vector2(x, y), font, ColorHelper.GetVgaColor(vgaColor)) { }

		public ShinyTextEntity(IEntityManager manager, String text, Vector2 position, SpriteFont font, Int32 vgaColor)
			: this(manager, text, position, font, ColorHelper.GetVgaColor(vgaColor)) { }

		public ShinyTextEntity(IEntityManager manager, String text, Int32 x, Int32 y, SpriteFont font, Color color)
			: this(manager, text, new Vector2(x, y), font, color) { }

		public ShinyTextEntity(IEntityManager manager, String text, Vector2 position, SpriteFont font, Color color)
			: base(manager)
			{
			_Text = text;
			_Position = position;
			_Font = font;
			_Color = color;
			}

		protected override void Update(GameTime gameTime)
			{
			if (FrameCount >= _Text.Length + 2)
				{
				// Replace self with static text
				Manager.AddEntity(new TextEntity(Manager, _Text, _Position, _Font, _Color));
				Finish();
				return;
				}

			base.Update(gameTime);
			}

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			var NormalText = SafeSubString(_Text, 0, FrameCount - 2);
			var MediumChar = SafeSubString(_Text, FrameCount - 2, 1);
			var BrightChar = SafeSubString(_Text, FrameCount - 1, 1);

			var CharPosition = _Position;

			if (NormalText.Length > 0)
				{
				spriteBatch.DrawString(_Font, NormalText, CharPosition, _Color);
				CharPosition = new Vector2(CharPosition.X + _Font.MeasureString(NormalText).X, CharPosition.Y);
				}

			if (MediumChar.Length > 0)
				{
				spriteBatch.DrawString(_Font, MediumChar, CharPosition, ColorHelper.GetCgaColor(7));
				CharPosition = new Vector2(CharPosition.X + _Font.MeasureString(MediumChar).X, CharPosition.Y);
				}

			if (BrightChar.Length > 0)
				{
				spriteBatch.DrawString(_Font, BrightChar, CharPosition, ColorHelper.GetCgaColor(15));
				}
			}

		private String SafeSubString(String text, Int32 start, Int32 length)
			{
			if (length <= 0)
				return String.Empty;

			if (start < 0)
				return String.Empty;

			if (start >= text.Length)
				return String.Empty;

			if (start + length >= text.Length)
				length = text.Length - start;

			return text.Substring(start, length);
			}
		}
	}
