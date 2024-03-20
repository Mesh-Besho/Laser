using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser.Entities
	{
	internal abstract class Entity
		{
		public IEntityManager Manager { get; }
		public Int32 DrawZ { get; protected set; }
		public Int32 FrameCount { get; private set; }

		protected Entity(IEntityManager manager)
			{
			Manager = manager;
			DrawZ = 0;
			FrameCount = 0;
			}

		/// <summary>
		/// Update one 'script frame'.
		/// </summary>
		internal virtual void Update(GameTime gameTime)
			{
			FrameCount++;
			}

		internal virtual void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch) { }

		public void Finish()
			{
			OnFinish();
			Manager.DestroyEntity(this);
			}

		protected virtual void OnFinish()
			{
			}
		}
	}
