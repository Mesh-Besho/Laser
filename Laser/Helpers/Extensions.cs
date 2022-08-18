using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal static class Extensions
		{
		internal static void Draw(this SpriteBatch spriteBatch, Sprite sprite, Vector2 position, Color color)
			{
			spriteBatch.Draw(sprite.Texture, position - sprite.Origin, color);
			}
		}
	}
