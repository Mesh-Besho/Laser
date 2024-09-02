using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using MeshBesho.MonoQB.Graphics;

namespace Laser.Entities
	{
	internal class RocketWeaponEntity : WeaponEntity
		{
		public RocketWeaponEntity(LevelCodeBlock level, SessionWeapon weapon)
			: base(level, weapon)
			{
			Name = "Missile";
			Damage = 256;

			AmmoSprite = new Sprite(Level.Game.Content.Load<Texture2D>("Rocket"));

			// Sound uses explosion exclusivity channel with higher priority to avoid playing many explosion sounds at once.
			// Priority degrades so that exclusivity lasts only 15 frames, much shorter than the actual length of the sound.
			FireSound = Manager.Content.Load<SoundEffect>("Sounds/FireRocket");
			FireSoundChannel = level.Game.SoundManager.GetChannel("Explosion");
			FireSoundPriority = 15;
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
