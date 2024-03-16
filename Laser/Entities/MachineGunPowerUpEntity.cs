using Microsoft.Xna.Framework;
using Laser.Helpers;

namespace Laser.Entities
	{
	internal class MachineGunPowerUpEntity : TargetBaseEntity
		{
		public MachineGunPowerUpEntity(LevelCodeBlock level, NewTargetLevelInstruction instruction = null)
			: base(level, "PowerUp1", instruction)
			{
			HitPoints = 1;
			Score = HitPoints * 100;
			}

		protected override Color GetDrawTint() => ColorHelper.GetCgaColor(HitPoints + 8);

		internal override void OnDestroy(WeaponEntity weapon, Vector2 hitLocation)
			{
			base.OnDestroy(weapon, hitLocation);

			Level.GetPlayer().GivePrimaryWeapon<MachineGunWeaponEntity>();
			}
		}
	}
