using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal static class DrawHelper
		{
		private static Texture2D _Pixel;
		private static Vector2 _Shift;

		internal static void Initialize(Texture2D pixel)
			{
			_Pixel = pixel;
			_Shift = new Vector2(1, 0);
			}

		internal static void Draw(this SpriteBatch spriteBatch, Sprite sprite, Int32 frame, Vector2 position, Color color)
			{
			spriteBatch.Draw(sprite.Texture, position, sprite.GetSourceRectangle(frame), color, 0f, sprite.Origin, 1f, SpriteEffects.None, 0);
			}

		internal static void DrawString(this SpriteBatch spriteBatch, SpriteFont font, String text, Vector2 position, Color color)
			{
			spriteBatch.DrawString(font, text, position, color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0);
			}

		internal static void DrawString3DCenter(this SpriteBatch spriteBatch, SpriteFont font, String text, Color color)
			{
			var TextSize = font.MeasureString(text);
			DrawString3D(spriteBatch, font, text, 160 - (Int32)(TextSize.X / 2), 100 - (Int32)(TextSize.Y / 2), color);
			}

		internal static void DrawString3D(this SpriteBatch spriteBatch, SpriteFont font, String text, Int32 x, Int32 y, Color color)
			{
			spriteBatch.DrawString(font, text, new Vector2(x - 1, y - 1), Color.Black);
			spriteBatch.DrawString(font, text, new Vector2(x - 1, y + 1), Color.Black);
			spriteBatch.DrawString(font, text, new Vector2(x + 1, y - 1), Color.Black);
			spriteBatch.DrawString(font, text, new Vector2(x + 1, y + 1), Color.Black);
			spriteBatch.DrawString(font, text, new Vector2(x, y), color);
			}

		internal static void DrawRectangle(this SpriteBatch spriteBatch,  Rectangle rectangle, Color color)
			{
			spriteBatch.Draw(_Pixel, rectangle, color);
			}

		internal static void DrawLine(this SpriteBatch spriteBatch, Vector2 from, Vector2 to, Color color)
			{
			if (from.X == to.X)
				DrawLineVertical(spriteBatch, from, to, color);

			else if (from.Y == to.Y)
				DrawLineHorizontal(spriteBatch, from, to, color);

			else
				{
				from += _Shift;
				to += _Shift;
				var distance = Vector2.Distance(from, to);
				var angle = (Single)Math.Atan2(to.Y - from.Y, to.X - from.X);
				var origin = new Vector2(0f, 0f);
				var thickness = 1f;
				var scale = new Vector2(distance + 1, thickness);
				spriteBatch.Draw(_Pixel, from, null, color, angle, origin, scale, SpriteEffects.None, 0);
				}
			}

		private static void DrawLineVertical(SpriteBatch spriteBatch, Vector2 from, Vector2 to, Color color)
			{
			var Rect = new Rectangle((Int32)from.X, (Int32)from.Y, 1, (Int32)to.Y - (Int32)from.Y + 1);
			spriteBatch.Draw(_Pixel, Rect, color);
			}

		private static void DrawLineHorizontal(SpriteBatch spriteBatch, Vector2 from, Vector2 to, Color color)
			{
			var Rect = new Rectangle((Int32)from.X, (Int32)from.Y, (Int32)to.X - (Int32)from.X + 1, 1);
			spriteBatch.Draw(_Pixel, Rect, color);
			}
		}
	}
