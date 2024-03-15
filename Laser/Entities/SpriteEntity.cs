using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser.Entities
	{
	internal class SpriteEntity : Entity
		{
		public Sprite Sprite { get; set; }
		public Vector2 Position { get; set; }

		public SpriteEntity(IEntityManager manager, Sprite sprite)
			: this(manager, sprite, Vector2.Zero)
			{
			}

		public SpriteEntity(IEntityManager manager, Texture2D texture)
			: this(manager, texture, Vector2.Zero)
			{
			}

		public SpriteEntity(IEntityManager manager, Texture2D texture, Vector2 position)
			: base(manager)
			{
			Position = position;
			Sprite = new Sprite(texture);
			Sprite.SetOriginCenter();
			}

		public SpriteEntity(IEntityManager manager, Sprite sprite, Vector2 position)
			: base(manager)
			{
			Position = position;
			Sprite = sprite;
			}


		internal override void Update(GameTime gameTime)
			{
			if (FrameCount >= Sprite.FrameCount - 1)
				{
				Finish();
				return;
				}

			base.Update(gameTime);
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			spriteBatch.Draw(Sprite, FrameCount % Sprite.FrameCount, Position, Color.White);
			}
		}
	}
