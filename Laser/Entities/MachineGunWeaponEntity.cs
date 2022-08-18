using Microsoft.Xna.Framework.Input;
using Laser.Helpers;

namespace Laser.Entities
	{
	internal class MachineGunWeaponEntity : WeaponEntity
		{
		public MachineGunWeaponEntity(LevelBlock level)
			: base(level)
			{
			}

		internal override void Update()
			{
			base.Update();

			if (Level.Game.MouseInfo.LeftButton != ButtonState.Pressed || HoldCount % 2 != 0)
				return;

			Manager.AddEntity(new WeaponFireEntity(Level, ColorHelper.GetCgaColor(14)));
			Shoot();
			}
		}
	}