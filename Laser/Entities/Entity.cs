using Microsoft.Xna.Framework.Graphics;

namespace Laser.Entities
	{
	internal abstract class Entity
		{
		public IEntityManager Manager { get; }

		protected Entity(IEntityManager manager)
			{
			Manager = manager;
			}

		/// <summary>
		/// Update one 'script frame'.
		/// </summary>
		internal abstract void Update();

		internal virtual void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch) { }

		public void Finish() => Manager.DestroyEntity(this);
		}
	}
