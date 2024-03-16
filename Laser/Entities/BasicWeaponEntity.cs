using Laser.Helpers;

namespace Laser.Entities
	{
	internal class BasicWeaponEntity : WeaponEntity
		{
		public BasicWeaponEntity(LevelCodeBlock level, PlayerEntity owner)
			: base(level, owner)
			{
			Name = "Laser";
			}

		internal override void TriggerDown()
			{
			base.TriggerDown();

			OnFire();
			}

		protected override void OnFire()
			{
			Manager.AddEntity(new WeaponFireEntity(Level, ColorHelper.GetCgaColor(12)));

			base.OnFire();
			}

		internal override WeaponInfo GetInfo() => new WeaponInfo(Name);
		}
	}
