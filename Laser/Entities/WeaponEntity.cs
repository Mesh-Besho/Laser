using System;
using System.Threading;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace Laser.Entities
	{
	internal abstract class WeaponEntity : Entity
		{
		public LevelCodeBlock Level { get; }
		public PlayerEntity Owner { get; }

		public String Name { get; protected set; }
		public Sprite AmmoSprite { get; protected set; }
		public SoundEffect FireSound { get; protected set; }
		public Boolean FireSoundLoops { get; protected set; }
		public SoundEntity.ChannelExclusivity? FireSoundExclusivity { get; protected set; }

		public Boolean RequiresAmmo { get; protected set; }
		public Int32 Ammo { get; set; }
		public Int32 MaxAmmo { get; protected set; }
		public Int32 Damage { get; protected set; }

		protected Boolean IsTriggerDown { get; private set; }
		protected Int32 HoldCount { get; private set; }

		private CancellationTokenSource _SoundCancellationSource;

		public WeaponEntity(LevelCodeBlock level, PlayerEntity owner, Boolean requiresAmmo)
			: base(level)
			{
			Owner = owner;
			Level = level;
			Damage = 1;
			RequiresAmmo = requiresAmmo;
			}

		internal override void Update(GameTime gameTime)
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
			if (RequiresAmmo && Ammo <= 0)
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
				Manager.AddEntity(new SoundEntity(Manager, FireSound, FireSoundLoops, _SoundCancellationSource.Token, exclusivity: FireSoundExclusivity));

			var HitLocation = Level.Game.MousePosition;
			var HitTargets = GetHitTargets(HitLocation);

			foreach(var hit in HitTargets)
				OnHitTarget(hit, (Manager.Game.Options.IsStrictClassicMode || HitTargets.Length > 1) ? hit.Position : HitLocation);

			if (!RequiresAmmo)
				return;

			Ammo--;

			if (Ammo == 0)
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

		internal virtual WeaponInfo GetInfo()
			{
			if (RequiresAmmo)
				return new WeaponInfo(Name, Ammo, MaxAmmo);

			return new WeaponInfo(Name);
			}

		internal virtual void ScavengeAmmo(WeaponEntity newWeapon)
			{
			if(newWeapon == null || newWeapon.GetType() != GetType())
				return;

			AdjustAmmo(newWeapon.Ammo);
			}

		internal void AdjustAmmo(Int32 value)
			{
			Ammo += value;

			if (Ammo < 0)
				Ammo = 0;

			else if (Ammo > MaxAmmo)
				Ammo = MaxAmmo;
			}

		protected override void OnFinish()
			{
			StopFireSound();
			base.OnFinish();
			}
		}
	}
