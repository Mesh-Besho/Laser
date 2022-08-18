using Laser.Helpers;

namespace Laser.Entities
	{
	internal class BasicWeaponEntity : WeaponEntity
		{
		public BasicWeaponEntity(LevelBlock level)
			: base(level)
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
		}
	}
