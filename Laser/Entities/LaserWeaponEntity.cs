using Laser.Helpers;
using Microsoft.Xna.Framework.Audio;

namespace Laser.Entities
	{
	internal class LaserWeaponEntity : WeaponEntity
		{
		public LaserWeaponEntity(LevelCodeBlock level, PlayerEntity owner)
			: base(level, owner, requiresAmmo: false)
			{
			Name = "Laser";
			FireSound = Manager.Content.Load<SoundEffect>("Sounds\\FireLaser");
			}

		internal override void TriggerDown()
			{
			base.TriggerDown();

			Fire();
			}

		protected override void OnFire()
			{
			base.OnFire();

			Manager.AddEntity(new WeaponFireEntity(Level, ColorHelper.GetCgaColor(12)));
			}

		internal override WeaponInfo GetInfo() => new WeaponInfo(Name);
		}
	}
