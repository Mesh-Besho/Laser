using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal class Sprite
		{
		private Rectangle[] _Frames;
		
		public Int32 FrameCount => _Frames.Length;

		public Sprite(Texture2D texture)
			{
			Texture = texture;
			Size = new Vector2(texture.Width, texture.Height);

			_Frames = new[] { new Rectangle(0, 0, texture.Width, texture.Height) };
			}

		public Sprite(Texture2D texture, Vector2 origin, Vector2 offset, Vector2 size)
			{
			Texture = texture;
			Size = size;
			Origin = origin;
			
			_Frames = new[] { new Rectangle((Int32)offset.X, (Int32)offset.Y, (Int32)size.X, (Int32)size.Y) };
			}

		/// <summary>
		/// Create a set of sprites from a sprite sheet texture.
		/// </summary>
		/// <param name="texture">Source texture.</param>
		/// <param name="origin">Point of origin within each sprite frame.</param>
		/// <param name="offset">Offset into source texture to start reading frames.</param>
		/// <param name="size">Size of each frame.</param>
		/// <param name="frameCount">Number of frames aligned sequentially in the major axis (X).</param>
		/// <param name="frameWrap">Number of frames to read on major axis (X) before moving along minor axis (Y).</param>
		public Sprite(Texture2D texture, Vector2 origin, Vector2 offset, Vector2 size, Int32 frameCount, Int32 frameWrap = 0)
			{
			Texture = texture;
			Size = size;
			Origin = origin;

			_Frames = new Rectangle[frameCount];

			var CellX = 0;
			var CellY = 0;

			for (var i = 0; i < frameCount; i++)
				{
				_Frames[i] = new Rectangle((Int32)offset.X + (Int32)(CellX * size.X), (Int32)offset.Y + (Int32)(CellY * size.Y), (Int32)size.X, (Int32)size.Y);

				CellX++;

				if (frameWrap > 0 && CellX == frameWrap)
					{
					CellX = 0;
					CellY++;
					}
				}
			}

		/// <summary>
		/// Texture from which sprite is drawn.
		/// </summary>
		public Texture2D Texture { get; set; }

		/// <summary>
		/// Position on the texture where sprite is found.
		/// </summary>
		public Rectangle GetSourceRectangle(Int32 frame) => _Frames[frame];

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

		internal Color[] GetCollisionTextureData(out Int32 width, out Int32 height)
			{
			var Area = GetSourceRectangle(0);
			var Data = new Color[Area.Width * Area.Height];
			Texture.GetData<Color>(0, Area, Data, 0, Data.Length);
			
			width = Area.Width;
			height = Area.Height;
			return Data;
			}

		internal Color GetPixel(Int32 x, Int32 y)
			{
			var SpriteArea = GetSourceRectangle(0);
			var PixelArea = new Rectangle(SpriteArea.X + x, SpriteArea.Y + y, 1, 1);
			var Data = new Color[1];
			Texture.GetData<Color>(0, PixelArea, Data, 0, Data.Length);

			return Data[0];
			}
		}
	}
