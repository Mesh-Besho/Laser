using Laser.Entities;
using Microsoft.Xna.Framework.Content;

namespace Laser
	{
	internal interface IEntityManager
		{
		ContentManager Content { get; }

		void AddEntity(Entity entity);
		void DestroyEntity(Entity entity);
		T[] GetEntities<T>() where T : Entity;
		}
	}
