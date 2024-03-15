using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Laser.Entities
	{
	internal abstract class WeaponEntity : Entity
		{
		public LevelCodeBlock Level { get; }
		public PlayerEntity Owner { get; }

		protected Int32 HoldCount { get; set; }

		public WeaponEntity(LevelCodeBlock level, PlayerEntity owner)
			: base(level)
			{
			Owner = owner;
			Level = level;
			}

		internal override void Update(GameTime gameTime)
			{
			if (Level.Game.MouseInfo.LeftButton == ButtonState.Pressed)
				HoldCount++;

			else
				HoldCount = -1;
			}

		protected void Shoot()
			{
			var Targets = Manager.GetEntities<TargetBaseEntity>();
			var HitLocation = Level.Game.MousePosition;

			foreach (var target in Targets)
				{
				if (target.HitTest(HitLocation))
					{
					target.OnHit(this, HitLocation);
					return;
					}
				}
			}

		internal abstract WeaponInfo GetInfo();
		}
	}
