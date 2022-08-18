using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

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

		internal static void Draw(this SpriteBatch spriteBatch, Sprite sprite, Vector2 position, Color color)
			{
			spriteBatch.Draw(sprite.Texture, position - sprite.Origin, color);
			}

		internal static void DrawLine(this SpriteBatch spriteBatch, Vector2 from, Vector2 to, Color color)
			{
			from += _Shift;
			to += _Shift;
			var distance = Vector2.Distance(from, to);
			var angle = (float)Math.Atan2(to.Y - from.Y, to.X - from.X);
			var origin = new Vector2(0f, 0f);
			var thickness = 1f;
			var scale = new Vector2(distance, thickness);
			spriteBatch.Draw(_Pixel, from, null, color, angle, origin, scale, SpriteEffects.None, 0);
			}
		}
	}
