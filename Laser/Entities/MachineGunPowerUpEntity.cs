using Microsoft.Xna.Framework;
using Laser.Helpers;
using Microsoft.Xna.Framework.Audio;

namespace Laser.Entities
	{
	internal class MachineGunPowerUpEntity : TargetBaseEntity
		{
		public SoundEffect CollectSound { get; protected set; }

		public MachineGunPowerUpEntity(LevelCodeBlock level, NewTargetLevelInstruction instruction = null)
			: base(level, "PowerUp1", instruction)
			{
			HitPoints = 1;
			Score = HitPoints * 100;
			CollectSound = Manager.Content.Load<SoundEffect>("Sounds\\PowerUpMachineGun");
			}

		protected override Color GetDrawTint() => ColorHelper.GetCgaColor(HitPoints + 8);

		internal override void OnDestroy(WeaponEntity weapon, Vector2 hitLocation)
			{
			base.OnDestroy(weapon, hitLocation);

			Level.GetPlayer().GivePrimaryWeapon<MachineGunWeaponEntity>();
			Manager.AddEntity(new SoundEntity(Manager, CollectSound));
			}
		}
	}
