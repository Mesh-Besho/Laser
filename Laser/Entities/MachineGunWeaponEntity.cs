using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Laser.Helpers;

namespace Laser.Entities
	{
	internal class MachineGunWeaponEntity : WeaponEntity
		{
		private Int32 _Ammo;
		private Int32 _MaxAmmo;

		public MachineGunWeaponEntity(LevelCodeBlock level, PlayerEntity owner)
			: base(level, owner)
			{
			_Ammo = _MaxAmmo = level.Game.Options.MaxMachineGunAmmo;
			}

		internal override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			if (Level.Game.MouseInfo.LeftButton != ButtonState.Pressed)
				return;

			_Ammo--;

			if(_Ammo < 0)
				{
				Owner.OnWeaponExpired(this);
				Finish();
				return;
				}

			if (HoldCount % 2 == 0)
				Manager.AddEntity(new WeaponFireEntity(Level, ColorHelper.GetCgaColor(14)));

			Shoot();
			}

		internal override WeaponInfo GetInfo()
			{
			return new WeaponInfo("Machine Gun", _Ammo, _MaxAmmo);
			}
		}
	}