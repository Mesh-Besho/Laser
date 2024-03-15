using System.Collections.Generic;
using System.Linq;
using Laser.Entities;

namespace Laser
	{
	internal class EntityCollection
		{
		private readonly List<Entity> _Entities;

		public EntityCollection()
        	{
			_Entities = new List<Entity>();
			}

		internal void Add(Entity entity) => _Entities.Add(entity);

		internal void Remove(Entity entity) => _Entities.Remove(entity);

		public T[] Get<T>() where T : Entity => _Entities.OfType<T>().ToArray();

		public Entity[] Get() => _Entities.ToArray();
		}
	}
