using Microsoft.Xna.Framework.Graphics;

namespace Laser.Entities
	{
	internal class RocketWeaponEntity : WeaponEntity
		{
		public RocketWeaponEntity(LevelCodeBlock level, PlayerEntity owner)
			: base(level, owner)
			{
			Name = "Missile";
			Ammo = 1;
			MaxAmmo = 15; // Any limit?
			Damage = 256;

			AmmoSprite = new Sprite(Level.Game.Content.Load<Texture2D>("Rocket"));
			}

		internal override void TriggerDown()
			{
			base.TriggerDown();

			OnFire();
			}

		protected override void OnFire()
			{
			if (Ammo < 1)
				return;

			Manager.AddEntity(new RocketFlashEntity(Level));

			Ammo--;

			var Targets = Manager.GetEntities<TargetBaseEntity>();

			foreach (var target in Targets)
				target.OnHit(this, target.Position);
			}
		}
	}
