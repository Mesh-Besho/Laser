using Microsoft.Xna.Framework;
using Laser.Helpers;

namespace Laser.Entities
	{
	internal class HealthPowerUpEntity : TargetBaseEntity
		{
		public HealthPowerUpEntity(LevelCodeBlock level, NewTargetLevelInstruction instruction = null)
			: base(level, "PowerUp2", instruction)
			{
			HitPoints = 7;
			Score = HitPoints * 100;
			}

		protected override Color GetDrawTint() => ColorHelper.GetCgaColor(HitPoints + 8);

		internal override void OnDestroy(WeaponEntity weapon, Vector2 hitLocation)
			{
			base.OnDestroy(weapon, hitLocation);

			// TODO: Could be wrong player?
			Level.Session.LocalPlayer.AdjustHealthTarget(500);
			}
		}
	}
