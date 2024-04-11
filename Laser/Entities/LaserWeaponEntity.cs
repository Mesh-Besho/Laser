using Laser.Helpers;
using Microsoft.Xna.Framework.Audio;

namespace Laser.Entities
	{
	internal class LaserWeaponEntity : WeaponEntity
		{
		public LaserWeaponEntity(LevelCodeBlock level, SessionWeapon weapon)
			: base(level, weapon)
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
		}
	}
