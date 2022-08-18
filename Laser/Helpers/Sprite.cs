using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Laser
	{
	internal class Sprite
		{
		public Sprite(Texture2D texture)
			{
			Texture = texture;
			Size = new Vector2(texture.Width, texture.Height);
			}

		/// <summary>
		/// Texture from which sprite is drawn.
		/// </summary>
		public Texture2D Texture { get; set; }

		/// <summary>
		/// Position on the texture where sprite is found.
		/// </summary>
		public Vector2 TextureOffset { get; set; }

		/// <summary>
		/// Size of the sprite on the texture.
		/// </summary>
		public Vector2 Size { get; set; }

		/// <summary>
		/// Point on the sprite considered to map to the 'position' of the entity using the sprite.
		/// </summary>
		public Vector2 Origin { get; set; }

		internal void SetOriginCenter()
			{
			// In this game we want only integer positions to keep the pixel grid sharp.
			Origin = new Vector2((Int32)(Size.X / 2), (Int32)(Size.Y / 2));
			}
		}
	}
