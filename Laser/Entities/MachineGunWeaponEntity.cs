using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Laser.Helpers;

namespace Laser.Entities
	{
	internal class MachineGunWeaponEntity : WeaponEntity
		{
		public MachineGunWeaponEntity(LevelCodeBlock level, PlayerEntity owner)
			: base(level, owner, requiresAmmo: true)
			{
			Ammo = MaxAmmo = level.Game.Options.MaxMachineGunAmmo;
			FireSound = Manager.Content.Load<SoundEffect>("Sounds\\FireMachineGun");
			FireSoundLoops = true;
			}

		internal override void TriggerDown()
			{
			base.TriggerDown();

			Fire();
			}

		protected override void OnFire()
			{
			base.OnFire();

			if (HoldCount % 2 == 0)
				Manager.AddEntity(new WeaponFireEntity(Level, ColorHelper.GetCgaColor(14)));
			}

		protected override void OnAmmoDepleted()
			{
			Owner.OnWeaponExpired(this);
			Finish();
			}

		internal override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			if (IsTriggerDown && HoldCount > 0)
				Fire();
			}

		internal override WeaponInfo GetInfo()
			{
			return new WeaponInfo("Machine Gun", Ammo, MaxAmmo);
			}
		}
	}
