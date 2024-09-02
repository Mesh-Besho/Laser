using System;
using System.Threading;
using MeshBesho.MonoQB.Entities;
using MeshBesho.MonoQB.Graphics;
using MeshBesho.MonoQB.Sound;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace Laser.Entities
	{
	internal abstract class WeaponEntity : Entity
		{
		public LevelCodeBlock Level { get; }
		public SessionWeapon Weapon { get; }

		public String Name { get; protected set; }
		public Sprite AmmoSprite { get; protected set; }
		public SoundEffect FireSound { get; protected set; }
		public Boolean FireSoundLoops { get; protected set; }
		public SoundChannel FireSoundChannel { get; protected set; }
		public Int32 FireSoundPriority { get; protected set; }

		public Int32 Damage { get; protected set; }

		protected Boolean IsTriggerDown { get; private set; }
		protected Int32 HoldCount { get; private set; }

		private CancellationTokenSource _SoundCancellationSource;

		internal static WeaponEntity FromSession(LevelCodeBlock level, SessionWeapon weapon)
			{
			if (weapon == null)
				return null;

			if (weapon.Type == WeaponType.Laser)
				return new LaserWeaponEntity(level, weapon);

			if (weapon.Type == WeaponType.MachineGun)
				return new MachineGunWeaponEntity(level, weapon);

			if (weapon.Type == WeaponType.Rocket)
				return new RocketWeaponEntity(level, weapon);

			throw new ArgumentOutOfRangeException($"Unknown weapon type '{weapon.Type}'");
			}

		public WeaponEntity(LevelCodeBlock level, SessionWeapon weapon)
			: base(level)
			{
			Level = level;
			Weapon = weapon;
			Damage = 1;
			}

		protected override void Update(GameTime gameTime)
			{
			if (IsTriggerDown)
				HoldCount++;
			}

		internal virtual void TriggerDown()
			{
			IsTriggerDown = true;

			_SoundCancellationSource = new CancellationTokenSource();
			}

		internal virtual void TriggerUp()
			{
			IsTriggerDown = false;
			HoldCount = 0;

			if (FireSound != null && FireSoundLoops)
				StopFireSound();
			}

		public Boolean Fire()
			{
			if (Weapon.RequiresAmmo && Weapon.Ammo <= 0)
				return false;

			OnFire();
			return true;
			}

		protected void StopFireSound()
			{
			_SoundCancellationSource?.Cancel();
			}

		protected virtual void OnFire()
			{
			if (FireSound != null && HoldCount == 0)
				Manager.AddEntity(new SoundEntity(Manager, FireSound, FireSoundChannel, FireSoundPriority, FireSoundLoops, _SoundCancellationSource.Token));

			var HitLocation = Level.Game.MousePosition;
			var HitTargets = GetHitTargets(HitLocation);

			foreach (var hit in HitTargets)
				OnHitTarget(hit, (Level.Game.Options.IsStrictClassicMode || HitTargets.Length > 1) ? hit.Position : HitLocation);

			if (!Weapon.RequiresAmmo)
				return;

			if (Weapon.AdjustAmmo(-1) == 0)
				OnAmmoDepleted();
			}

		protected virtual void OnAmmoDepleted()
			{
			}

		protected virtual void OnHitTarget(TargetBaseEntity target, Vector2 location)
			{
			target.OnHit(this, location);
			}

		protected virtual TargetBaseEntity[] GetHitTargets(Vector2 location)
			{
			var Targets = Manager.GetEntities<TargetBaseEntity>();

			foreach (var target in Targets)
				{
				if (target.HitTest(location))
					return new[] { target };
				}

			return Array.Empty<TargetBaseEntity>();
			}

		internal virtual void ScavengeAmmo(WeaponEntity newWeapon) => ScavengeAmmo(newWeapon.Weapon);

		internal virtual void ScavengeAmmo(SessionWeapon newWeapon)
			{
			if (newWeapon == null || newWeapon.Type != Weapon.Type)
				return;

			Weapon.AdjustAmmo(newWeapon.Ammo);
			}

		protected override void OnFinish()
			{
			StopFireSound();
			base.OnFinish();
			}
		}
	}
