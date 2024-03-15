using System;
using Microsoft.Xna.Framework;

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

		public PlayerEntity(LevelCodeBlock level)
			: base(level)
			{
			Level = level;

			Health = HealthTarget = level.Game.Options.MaxHealth;

			if(level.Game.Options.CheatStartWithMachineGun)
				Manager.AddEntity(PrimaryWeapon = new MachineGunWeaponEntity(Level, this));

			else
				Manager.AddEntity(PrimaryWeapon = new BasicWeaponEntity(Level, this));
			}

		internal override void Update(GameTime gameTime)
			{
			if (Health < HealthTarget)
				Health += Math.Min(10, HealthTarget - Health);

			else if (Health > HealthTarget)
				Health -= Math.Min(10, Health - HealthTarget);

			if (Health <= 0)
				Die();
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
			}

		public void ResetScore()
			{
			Score = 0;
			}

		internal void OnWeaponExpired(WeaponEntity weapon)
			{
			if (ReferenceEquals(PrimaryWeapon, weapon))
				Manager.AddEntity(PrimaryWeapon = new BasicWeaponEntity(Level, this));
			}

		internal void GiveWeapon(WeaponEntity weapon)
			{
			Manager.DestroyEntity(PrimaryWeapon);
			PrimaryWeapon = weapon;
			Manager.AddEntity(PrimaryWeapon);
			}
		}
	}
