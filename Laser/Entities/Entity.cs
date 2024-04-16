using System;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser.Entities
	{
	internal abstract class Entity
		{
		public Guid Id { get; protected set; } = Guid.NewGuid();

		public IEntityManager Manager { get; }
		public Int32 FrameCount { get; private set; }

		public virtual Int32 DrawZ => 0;

		protected Entity(IEntityManager manager)
			{
			Manager = manager;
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

		internal delegate Object StateDependencyResolver(Type type, Guid id, Action<Object> callback);

		internal static Entity LoadState(SaveFileSection data, StateDependencyResolver dependencyResolver)
			{
			var Type = GetEntityType(data);

			var Con = Type.GetConstructor(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance, new Type[] { typeof(SaveFileSection), typeof(StateDependencyResolver) });

			var Item = (Entity)Con.Invoke(new object[] { data, dependencyResolver });

			return Item;
			}

		private static Type GetEntityType(SaveFileSection data)
			{
			return data.Type switch
				{
				var value when value == TargetEntity.TypeId => typeof(TargetEntity),
				var value when value == LaserEntity.TypeId => typeof(LaserEntity),
				var value when value == TextEntity.TypeId => typeof(TextEntity),
				_ => throw new Exception($"Unknown entity type ID '{data.Type}'")
				};
			}

		internal virtual SaveFileSection SaveState() => null;
		}

	internal static class DRE
		{
		public static T Get<T>(this Entity.StateDependencyResolver resolver, Guid? id = null, Action<Object> callback = null)
			{
			return (T)resolver(typeof(T), id ?? Guid.Empty, callback);
			}
		}
	}
