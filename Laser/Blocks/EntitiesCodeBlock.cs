using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Laser.Entities;

namespace Laser
	{
	internal abstract class EntitiesCodeBlock : CodeBlock, IEntityManager
		{ 
		private readonly EntityCollection _Entities;

		public EntitiesCodeBlock(LaserGame game)
			: base(game)
			{
			_Entities = new EntityCollection();
			}

        internal override void Update(GameTime gameTime)
			{
			foreach (var entity in GetEntities())
				entity.Update(gameTime);
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
			{
			var SortedEntities = GetEntities()
				.OrderBy(e => e.DrawZ);

			foreach (var entity in SortedEntities)
				entity.Draw(graphicsDevice, spriteBatch);
			}

		#region IEntityManager

		ContentManager IEntityManager.Content => Game.Content;

		void IEntityManager.AddEntity(Entity entity) => AddEntity(entity);

		void IEntityManager.AddEntity(params Entity[] entities) => _Entities.Add(entities);

		void IEntityManager.DestroyEntity(Entity entity) => DestroyEntity(entity);
		
		void IEntityManager.DestroyEntities<T>(Predicate<T> predicate = null) => DestroyEntities(predicate);

		void IEntityManager.ClearEntities() => ClearEntities();

		T[] IEntityManager.GetEntities<T>() => GetEntities<T>();

		protected virtual void AddEntity(Entity entity) => _Entities.Add(entity);
		
		protected virtual void AddEntity(params Entity[] entities) => _Entities.Add(entities);

		protected virtual void DestroyEntity(Entity entity) => _Entities.Remove(entity);

		protected virtual void DestroyEntities<T>(Predicate<T> predicate = null) where T : Entity => _Entities.Remove(e => e is T tE && (predicate == null || predicate(tE)));

		protected virtual void ClearEntities() => _Entities.Clear();

		public T[] GetEntities<T>() where T : Entity => _Entities.Get<T>();

		public Entity[] GetEntities() => _Entities.Get();

		#endregion
		}
	}
