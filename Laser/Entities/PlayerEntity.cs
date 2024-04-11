using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Laser.Input;

namespace Laser.Entities
	{
	internal class PlayerEntity : Entity
		{
		public LevelCodeBlock Level { get; }
		public SessionPlayer Player { get; }
		public WeaponEntity PrimaryWeapon { get; private set; }
		public WeaponEntity SecondaryWeapon { get; private set; }

		private Boolean _LeftMouseDown;
		private Boolean _RightMouseDown;

		public PlayerEntity(LevelCodeBlock level, SessionPlayer player)
			: base(level)
			{
			Level = level;
			Player = player;



			if (level.Game.Options.CheatStartWithMachineGun)
				GivePrimaryWeapon<MachineGunWeaponEntity>();

			else
				GivePrimaryWeapon<LaserWeaponEntity>();

			GiveSecondaryWeapon<RocketWeaponEntity>(Level.Game.Options.InitialRocketAmmo);
			}

		internal override void Update(GameTime gameTime)
			{
			if (Player.ApplyHealthTarget(10) <= 0)
				{
				Die();
				return;
				}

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

		internal void OnWeaponExpired(WeaponEntity weapon)
			{
			if (ReferenceEquals(PrimaryWeapon, weapon))
				GivePrimaryWeapon<LaserWeaponEntity>();
			}

		internal void GivePrimaryWeapon<T>(Int32? ammo = null) => GivePrimaryWeapon(CreateWeapon<T>(ammo));

		internal void GiveSecondaryWeapon<T>(Int32? ammo = null) => GiveSecondaryWeapon(CreateWeapon<T>(ammo));

		internal void GivePrimaryWeapon(WeaponEntity weapon)
			{
			var Existing = PrimaryWeapon;
			GiveWeapon(ref Existing, weapon);
			PrimaryWeapon = Existing;
			Player.PrimaryWeapon = Existing.Weapon;
			}

		internal void GiveSecondaryWeapon(WeaponEntity weapon)
			{
			var Existing = SecondaryWeapon;
			GiveWeapon(ref Existing, weapon);
			SecondaryWeapon = Existing;
			Player.SecondaryWeapon = Existing.Weapon;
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

		private WeaponEntity CreateWeapon<T>(Int32? ammo)
			{
			var Weapon = CreateWeapon<T>();

			if (ammo != null)
				Weapon.Weapon.SetAmmo(ammo.Value);

			return Weapon;
			}

		private WeaponEntity CreateWeapon<T>()
			{
			if (typeof(T) == typeof(LaserWeaponEntity))
				return new LaserWeaponEntity(Level, new SessionWeapon(Player, WeaponType.Laser));

			if (typeof(T) == typeof(MachineGunWeaponEntity))
				return new MachineGunWeaponEntity(Level, new SessionWeapon(Player, WeaponType.MachineGun));

			if (typeof(T) == typeof(RocketWeaponEntity))
				return new RocketWeaponEntity(Level, new SessionWeapon(Player, WeaponType.Rocket));

			throw new ArgumentOutOfRangeException();
			}
		}
	}
