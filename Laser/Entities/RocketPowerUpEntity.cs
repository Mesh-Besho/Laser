using Laser.Helpers;
using Microsoft.Xna.Framework;

namespace Laser.Entities
	{
	internal class RocketPowerUpEntity : TargetBaseEntity
		{
		public RocketPowerUpEntity(LevelCodeBlock level, NewTargetLevelInstruction instruction = null)
			: base(level, "PowerUp2", instruction)
			{
			HitPoints = 2;
			Score = HitPoints * 100;
			}

		protected override Color GetDrawTint() => ColorHelper.GetCgaColor(HitPoints + 8);

		internal override void OnDestroy(WeaponEntity weapon, Vector2 hitLocation)
			{
			base.OnDestroy(weapon, hitLocation);

			Level.GetPlayer().GiveSecondaryWeapon<RocketWeaponEntity>(ammo: 1);
			}
		}
	}
