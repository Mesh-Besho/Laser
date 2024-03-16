using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser.Entities
	{
	internal abstract class TargetBaseEntity : LevelEntity
		{
		public Int32 Score { get; set; }
		public Int32 HitPoints { get; set; }

		public TargetBaseEntity(LevelCodeBlock level, String textureName, NewTargetLevelInstruction instruction = null)
			: base(level)
			{
			DrawZ = LevelCodeBlock.LayerTargets;

			if (textureName != null)
				{
				Sprite = new Sprite(Manager.Content.Load<Texture2D>(textureName));
				Sprite.SetOriginCenter();
				}

			if (instruction != null)
				{
				HitPoints = instruction.Hitpoints;
				Position = level.GetStartPosition(instruction.Offset, Sprite);
				}
			}

		internal Boolean HitTest(Vector2 mousePosition)
			{
			// Does original do pixel-perfect or bounding box?

			var Bounds = new Rectangle((Position - Sprite.Origin).ToPoint(), Sprite.Size.ToPoint());
			return Bounds.Contains(mousePosition.ToPoint());
			}

		internal virtual void OnHit(WeaponEntity weapon, Vector2 hitLocation)
			{
			HitPoints-= weapon.Damage;

			if (HitPoints <= 0)
				OnDestroy(weapon, hitLocation);
			}

		internal virtual void OnDestroy(WeaponEntity weapon, Vector2 hitLocation)
			{
			Level.GetPlayer().AdjustScore(Score);

			Manager.AddEntity(new ExplosionEntity(Level, hitLocation));
			Manager.AddEntity(new ScoreFloaterEntity(Level, Score, hitLocation));
			Manager.DestroyEntity(this);
			}
		}
	}
