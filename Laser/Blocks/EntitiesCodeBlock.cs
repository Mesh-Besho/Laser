using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Laser.Entities;
using System.Collections.Generic;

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

		public void LoadEntities(SaveFileSection[] data, Func<Type, Guid, Object> dependencyResolver)
			{
			List<Tuple<Type, Guid, Action<Object>>> DependencyRequests = new List<Tuple<Type, Guid, Action<object>>>();

			Entity.StateDependencyResolver RegisterDependency = (type, id, callback) =>
				{
				var T = dependencyResolver(type, id);

				if (T != null)
					{
					callback?.Invoke(T);
					return T;
					}

				foreach (var e in _Entities.Get())
					if (e.GetType() == type && e.Id == id)
						{
						callback?.Invoke(e);
						return T;
						}

				if (callback != null)
					DependencyRequests.Add(new Tuple<Type, Guid, Action<object>>(type, id, callback));

				return null;
				};

			foreach (var entityData in data)
				AddEntity(Entity.LoadState(entityData, RegisterDependency));
			}

		public SaveFileSection[] SaveEntities(Func<Entity, Boolean> predicate = null)
			{
			IEnumerable<Entity> ToSave = _Entities.Get();

			if (predicate != null)
				ToSave = ToSave.Where(predicate);

			return ToSave
				.Select(e => e.SaveState())
				.Where(e => e != null)
				.ToArray();
			}

		#endregion
		}
	}
