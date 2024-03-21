using Laser.Entities;
using Microsoft.Xna.Framework.Content;

namespace Laser
	{
	internal interface IEntityManager
		{
		LaserGame Game { get; }
		ContentManager Content { get; }

		void AddEntity(Entity entity);
		void AddEntity(params Entity[] entities);
		void DestroyEntity(Entity entity);
		void ClearEntities();

		T[] GetEntities<T>() where T : Entity;
		}
	}
