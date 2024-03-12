using Laser.Helpers;

namespace Laser.Entities
	{
	internal class BasicWeaponEntity : WeaponEntity
		{
		public BasicWeaponEntity(LevelBlock level, PlayerEntity owner)
			: base(level, owner)
			{
			}

		internal override void Update()
			{
			base.Update();

			if (HoldCount != 0)
				return;
			
			Manager.AddEntity(new WeaponFireEntity(Level, ColorHelper.GetCgaColor(12)));
			Shoot();
			}

		internal override WeaponInfo GetInfo() => new WeaponInfo("Laser");
		}
	}
