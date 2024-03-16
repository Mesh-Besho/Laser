using System;
using Microsoft.Xna.Framework;

namespace Laser.Entities
	{
	internal abstract class WeaponEntity : Entity
		{
		public LevelCodeBlock Level { get; }
		public PlayerEntity Owner { get; }
		
		public String Name { get; protected set; }
		public Sprite AmmoSprite { get; protected set; }

		public Int32 Ammo { get; set; }
		public Int32 MaxAmmo { get; protected set; }
		public Int32 Damage { get; protected set; }

		protected Boolean IsTriggerDown { get; private set; }
		protected Int32 HoldCount { get; private set; }

		public WeaponEntity(LevelCodeBlock level, PlayerEntity owner)
			: base(level)
			{
			Owner = owner;
			Level = level;
			Damage = 1;
			}

		internal override void Update(GameTime gameTime)
			{
			if (IsTriggerDown)
				HoldCount++;
			}

		internal virtual void TriggerDown()
			{
			IsTriggerDown = true;
			}
		
		internal virtual void TriggerUp()
			{
			IsTriggerDown = false;
			HoldCount = 0;
			}

		protected virtual void OnFire()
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

		internal virtual WeaponInfo GetInfo() => new WeaponInfo(Name, Ammo, MaxAmmo);

		internal virtual void ScavengeAmmo(WeaponEntity newWeapon)
			{
			if(newWeapon == null || newWeapon.GetType() != GetType())
				return;

			AdjustAmmo(newWeapon.Ammo);
			}

		internal void AdjustAmmo(Int32 value)
			{
			Ammo += value;

			if (Ammo < 0)
				Ammo = 0;

			else if (Ammo > MaxAmmo)
				Ammo = MaxAmmo;
			}
		}
	}
