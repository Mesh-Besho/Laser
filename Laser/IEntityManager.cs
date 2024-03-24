using System;
using Microsoft.Xna.Framework.Content;
using Laser.Entities;

namespace Laser
	{
	internal interface IEntityManager
		{
		LaserGame Game { get; }
		ContentManager Content { get; }

		void AddEntity(Entity entity);
		void AddEntity(params Entity[] entities);
		void DestroyEntity(Entity entity);
		void DestroyEntities<T>(Predicate<T> predicate = null) where T : Entity;
		void ClearEntities();

		T[] GetEntities<T>() where T : Entity;
		}
	}
