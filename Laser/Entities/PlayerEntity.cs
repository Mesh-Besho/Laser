using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Laser.Input;

namespace Laser.Entities
	{
	internal class PlayerEntity : Entity
		{
		public LevelCodeBlock Level { get; }
		public WeaponEntity PrimaryWeapon { get; private set; }
		public WeaponEntity SecondaryWeapon { get; private set; }

		public Int32 Health { get; private set; }
		public Int32 HealthTarget { get; private set; }

		public Int32 Score { get; private set; }

		private Boolean _LeftMouseDown;
		private Boolean _RightMouseDown;

		public PlayerEntity(LevelCodeBlock level)
			: base(level)
			{
			Level = level;

			Health = HealthTarget = level.Game.Options.MaxHealth;

			if (level.Game.Options.CheatStartWithMachineGun)
				GivePrimaryWeapon<MachineGunWeaponEntity>();

			else
				GivePrimaryWeapon<LaserWeaponEntity>();

			GiveSecondaryWeapon<RocketWeaponEntity>(Level.Game.Options.InitialRocketAmmo);
			}

		internal override void Update(GameTime gameTime)
			{
			if (Health < HealthTarget)
				Health += Math.Min(10, HealthTarget - Health);

			else if (Health > HealthTarget)
				Health -= Math.Min(10, Health - HealthTarget);

			if (Health <= 0)
				Die();

			if (Level.Game.Input.GetButton(MouseButtons.Primary).IsDown)
				{
				if (!_LeftMouseDown)
					PrimaryWeapon?.TriggerDown();

				_LeftMouseDown = true;
				}

			else
				{
				if (_LeftMouseDown)
					PrimaryWeapon?.TriggerUp();
				
				_LeftMouseDown = false;
				}

			if (Level.Game.Input.GetButton(MouseButtons.Secondary).IsDown)
				{
				if (!_RightMouseDown)
					SecondaryWeapon?.TriggerDown();

				_RightMouseDown = true;
				}

			else
				{
				if (_RightMouseDown)
					SecondaryWeapon?.TriggerUp();

				_RightMouseDown = false;
				}

			}

		public void Die()
			{
			Level?.OnPlayerDie(this);
			Finish();
			}

		public void AdjustHealthTarget(Int32 value)
			{
			HealthTarget += value;

			if (HealthTarget < 0)
				HealthTarget = 0;

			else if (HealthTarget > Level.Game.Options.MaxHealth)
				HealthTarget = Level.Game.Options.MaxHealth;
			}

		public void AdjustScore(Int32 score)
			{
			Score += score;

			if (Score < 0)
				Score = 0;
			}

		public void ResetScore()
			{
			Score = 0;
			}

		internal void OnWeaponExpired(WeaponEntity weapon)
			{
			if (ReferenceEquals(PrimaryWeapon, weapon))
				Manager.AddEntity(PrimaryWeapon = new LaserWeaponEntity(Level, this));
			}

		internal void GivePrimaryWeapon<T>(Int32? ammo = null)
			{
			var Weapon = CreateWeapon<T>();
			Weapon.Ammo = ammo ?? Weapon.Ammo;

			GivePrimaryWeapon(Weapon);
			}

		internal void GiveSecondaryWeapon<T>(Int32? ammo = null)
			{
			var Weapon = CreateWeapon<T>();
			Weapon.Ammo = ammo ?? Weapon.Ammo;

			GiveSecondaryWeapon(Weapon);
			}

		internal void GivePrimaryWeapon(WeaponEntity weapon)
			{
			var Existing = PrimaryWeapon;
			GiveWeapon(ref Existing, weapon);
			PrimaryWeapon = Existing;
			}

		internal void GiveSecondaryWeapon(WeaponEntity weapon)
			{
			var Existing = SecondaryWeapon;
			GiveWeapon(ref Existing, weapon);
			SecondaryWeapon = Existing;
			}

		private void GiveWeapon(ref WeaponEntity currentWeapon, WeaponEntity newWeapon)
			{
			if (currentWeapon != null && currentWeapon.GetType() == newWeapon.GetType())
				currentWeapon.ScavengeAmmo(newWeapon);

			else
				{
				if (currentWeapon != null)
					Manager.DestroyEntity(currentWeapon);

				currentWeapon = newWeapon;
				Manager.AddEntity(currentWeapon);
				}
			}

		private WeaponEntity CreateWeapon<T>()
			{
			if (typeof(T) == typeof(LaserWeaponEntity))
				return new LaserWeaponEntity(Level, this);

			if (typeof(T) == typeof(MachineGunWeaponEntity))
				return new MachineGunWeaponEntity(Level, this);

			if (typeof(T) == typeof(RocketWeaponEntity))
				return new RocketWeaponEntity(Level, this);

			throw new ArgumentOutOfRangeException();
			}
		}
	}
