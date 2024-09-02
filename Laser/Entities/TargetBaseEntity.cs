using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MeshBesho.MonoQB.Graphics;
using MeshBesho.MonoQB.Storage.Save;

namespace Laser.Entities
	{
	internal abstract class TargetBaseEntity : LevelEntity
		{
		public Int32 Score { get; set; }
		public Int32 HitPoints { get; set; }

		public TargetBaseEntity(LevelCodeBlock level, String textureName = null, NewTargetLevelInstruction instruction = null)
			: base(level)
			{
			if (textureName != null)
				SetSprite(textureName);

			if (instruction != null)
				{
				HitPoints = instruction.Hitpoints;
				Position = level.GetStartPosition(instruction.Offset, Sprite);
				}
			}

		protected TargetBaseEntity(SaveFileSection data, IEntityLoadContext loadContext, String textureName = null)
			: base(data, loadContext)
			{
			if (textureName != null)
				SetSprite(textureName);

			Score = data.GetInt32("S");
			HitPoints = data.GetInt32("H");
			}

		protected void SetSprite(String textureName)
			{
			Sprite = new Sprite(Manager.Content.Load<Texture2D>(textureName));
			Sprite.SetOriginCenter();
			}

		protected override void SaveState(SaveFileSection data)
			{
			base.SaveState(data);

			data.SetInt32("S", Score);
			data.SetInt32("H", HitPoints);
			}

		internal Boolean HitTest(Vector2 mousePosition)
			{
			// Bounding box first
			var Bounds = new Rectangle((Position - Sprite.Origin).ToPoint(), Sprite.Size.ToPoint());
			if (Bounds.Contains(mousePosition.ToPoint()))
				{
				// Pixel-perfect test if collision is likely
				var Pixel = Sprite.GetPixel((Int32)mousePosition.X - Bounds.X, (Int32)mousePosition.Y - Bounds.Y);
				return Pixel.A > 0;
				}

			return false;
			}

		internal virtual void OnHit(WeaponEntity weapon, Vector2 hitLocation)
			{
			HitPoints -= weapon.Damage;

			if (HitPoints <= 0)
				OnDestroy(weapon, hitLocation);
			}

		internal virtual void OnDestroy(WeaponEntity weapon, Vector2 hitLocation)
			{
			// TODO: Might wrong player?
			Level.Session.LocalPlayer.AdjustScore(Score);

			Manager.AddEntity(new ExplosionEntity(Level, hitLocation));
			Manager.AddEntity(new ScoreFloaterEntity(Level, Score, hitLocation));
			Manager.DestroyEntity(this);
			}

		protected override void OnLeavingScreen()
			{
			base.OnLeavingScreen();

			// Punish all players
			foreach (var player in Level.Session.Players)
				player.AdjustScore(0 - (Score / 2));
			}

		public override Int32 DrawZ => LevelCodeBlock.LayerTargets;
		}
	}
