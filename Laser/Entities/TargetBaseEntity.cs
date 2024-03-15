using Microsoft.Xna.Framework;
using System;

namespace Laser.Entities
	{
	internal abstract class TargetBaseEntity : LevelEntity
		{
		public Int32 Score { get; set; }
		public Int32 HitPoints { get; set; }

		protected TargetBaseEntity(LevelCodeBlock level)
			: base(level)
			{
			}

		internal Boolean HitTest(Vector2 mousePosition)
			{
			// Does original do pixel-perfect or bounding box?

			var Bounds = new Rectangle((Position - Sprite.Origin).ToPoint(), Sprite.Size.ToPoint());
			return Bounds.Contains(mousePosition.ToPoint());
			}

		internal virtual void OnHit(WeaponEntity weapon, Vector2 hitLocation)
			{
			HitPoints--;

			if (HitPoints == 0)
				OnDestroy(weapon, hitLocation);
			}

		private void OnDestroy(WeaponEntity weapon, Vector2 hitLocation)
			{
			Level.GetPlayer().AdjustScore(Score);

			Manager.AddEntity(new ExplosionEntity(Level, hitLocation));
			Manager.AddEntity(new ScoreFloaterEntity(Level, Score, hitLocation));
			Manager.DestroyEntity(this);
			}
		}
	}
