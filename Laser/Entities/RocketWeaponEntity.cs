using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace Laser.Entities
	{
	internal class RocketWeaponEntity : WeaponEntity
		{
		public RocketWeaponEntity(LevelCodeBlock level, PlayerEntity owner)
			: base(level, owner, requiresAmmo: true)
			{
			Name = "Missile";
			Ammo = 1;
			MaxAmmo = 15; // Any limit?
			Damage = 256;

			AmmoSprite = new Sprite(Level.Game.Content.Load<Texture2D>("Rocket"));

			// Sound uses explosion exclusivity channel with higher priority to avoid playing many explosion sounds at once.
			// Priority degrades so that exclusivity lasts only 20 frames, much shorter than the actual length of the sound.

			FireSound = Manager.Content.Load<SoundEffect>("Sounds\\FireRocket");
			FireSoundExclusivity = new SoundEntity.ChannelExclusivity("Explosion", 20) { StopOtherImmediately = false, PriorityDegrades = true };
			}

		internal override void TriggerDown()
			{
			base.TriggerDown();

			Fire();
			}

		protected override void OnFire()
			{
			base.OnFire();

			Manager.AddEntity(new RocketFlashEntity(Level));
			}

		protected override TargetBaseEntity[] GetHitTargets(Vector2 location)
			{
			return Manager.GetEntities<TargetBaseEntity>();
			}
		}
	}
