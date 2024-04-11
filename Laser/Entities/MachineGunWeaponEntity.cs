using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Laser.Helpers;

namespace Laser.Entities
	{
	internal class MachineGunWeaponEntity : WeaponEntity
		{
		public MachineGunWeaponEntity(LevelCodeBlock level, SessionWeapon weapon)
			: base(level, weapon)
			{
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
			Level.GetPlayer().OnWeaponExpired(this);
			Finish();
			}

		internal override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			if (IsTriggerDown && HoldCount > 0)
				Fire();
			}
		}
	}
