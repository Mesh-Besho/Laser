using System;
using Microsoft.Xna.Framework;
using Laser.Helpers;

namespace Laser.Entities
	{
	internal class MachineGunWeaponEntity : WeaponEntity
		{
		public MachineGunWeaponEntity(LevelCodeBlock level, PlayerEntity owner)
			: base(level, owner)
			{
			Ammo = MaxAmmo = level.Game.Options.MaxMachineGunAmmo;
			}

		internal override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			if (IsTriggerDown)
				OnFire();
			}

		protected override void OnFire()
			{
			Ammo--;

			if (Ammo < 0)
				{
				Owner.OnWeaponExpired(this);
				Finish();
				return;
				}

			if (HoldCount % 2 == 0)
				Manager.AddEntity(new WeaponFireEntity(Level, ColorHelper.GetCgaColor(14)));

			base.OnFire();
			}

		internal override WeaponInfo GetInfo()
			{
			return new WeaponInfo("Machine Gun", Ammo, MaxAmmo);
			}
		}
	}
