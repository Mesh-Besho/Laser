using System;
using Microsoft.Xna.Framework.Input;

namespace Laser.Entities
	{
	internal abstract class WeaponEntity : Entity
		{
		public LevelBlock Level { get; }
		protected Int32 HoldCount { get; set; }

		public WeaponEntity(LevelBlock level)
			: base(level)
			{
			Level = level;
			}

		internal override void Update()
			{
			if (Level.Game.MouseInfo.LeftButton == ButtonState.Pressed)
				HoldCount++;

			else
				HoldCount = -1;
			}

		protected void Shoot()
			{
			var Targets = Manager.GetEntities<TargetEntity>();

			foreach (var target in Targets)
				{
				if (target.HitTest(Level.Game.MousePosition))
					{
					Manager.AddEntity(new ExplosionEntity(Level, Level.Game.MousePosition));
					Manager.DestroyEntity(target);
					return;
					}
				}
			}
		}
	}