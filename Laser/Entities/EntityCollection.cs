using System;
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

		internal void Add(params Entity[] entities) => _Entities.AddRange(entities);

		internal void Remove(Entity entity) => _Entities.Remove(entity);

		internal void Remove(Predicate<Entity> predicate)
			{
			var Matches = _Entities
				.Where(e => predicate(e))
				.ToArray();

			foreach (var match in Matches)
				_Entities.Remove(match);
			}

		internal void Clear() => _Entities.Clear();

		public T[] Get<T>() where T : Entity => _Entities.OfType<T>().ToArray();

		public Entity[] Get() => _Entities.ToArray();
		}
	}
