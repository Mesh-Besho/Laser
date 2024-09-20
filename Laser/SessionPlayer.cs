using System;
using System.Reflection.Emit;
using MeshBesho.MonoQB.Storage.Save;
using Laser.Entities;

namespace Laser
	{
	internal class SessionPlayer
		{
		public static readonly Guid TypeId = Guid.Parse("1E30FF71-3ED9-484D-8AAB-A0519DC7D05B");

		public Session Session { get; }
		public LaserGame Game => Session.Game;

		public Int32 Health { get; set; }
		public Int32 HealthTarget { get; set; }
		public Boolean Invincible { get; set; }

		public Int64 Score { get; set; }
		public ScoreboardEntryFlags ScoreFlags { get; set; }

		public SessionWeapon PrimaryWeapon { get; set; }
		public SessionWeapon SecondaryWeapon { get; set; }

		public SessionPlayer(Session session)
			{
			Session = session;
			Health = HealthTarget = Game.Options.MaxHealth;

			if (Game.Options.CheatStartWithMachineGun)
				PrimaryWeapon = new SessionWeapon(this, WeaponType.MachineGun);

			else
				PrimaryWeapon = new SessionWeapon(this, WeaponType.Laser);

			SecondaryWeapon = new SessionWeapon(this, WeaponType.Rocket);
			}

		/// <summary>
		/// Adjust <see cref="Health"/> towards <see cref="HealthTarget"/> by at most <paramref name="step"/>.
		/// </summary>
		/// <param name="step">Maximum change to <see cref="Health"/> allowed.</param>
		/// <returns>Player's health after any adjustment applied.</returns>
		public Int32 ApplyHealthTarget(Int32 step)
			{
			if (Invincible)
				return Health = Game.Options.MaxHealth;

			if (Health < HealthTarget)
				Health += Math.Min(step, HealthTarget - Health);

			else if (Health > HealthTarget)
				Health -= Math.Min(step, Health - HealthTarget);

			return Health;
			}

		public void AdjustHealthTarget(Int32 value)
			{
			HealthTarget += value;

			if (HealthTarget < 0)
				HealthTarget = 0;

			else if (HealthTarget > Game.Options.MaxHealth)
				HealthTarget = Game.Options.MaxHealth;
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

		internal static SessionPlayer LoadState(Session session, SaveFileSection data)
			{
			var Result = new SessionPlayer(session);
			Result.LoadState(data);
			return Result;
			}

		private void LoadState(SaveFileSection data)
			{
			Health = data.GetInt32("H");
			HealthTarget = data.GetInt32("HT");
			Invincible = data.GetBoolean("I");
			Score = data.GetInt64("S");

			if (data.TryGetSection("W1", out var primaryWeaponSection))
				PrimaryWeapon = SessionWeapon.LoadState(this, primaryWeaponSection);

			if (data.TryGetSection("W2", out var secondaryWeaponSection))
				SecondaryWeapon = SessionWeapon.LoadState(this, secondaryWeaponSection);
			}

		internal SaveFileSection SaveState()
			{
			var Data = new SaveFileSection(TypeId);

			Data.SetInt32("H", Health);
			Data.SetInt32("HT", HealthTarget);
			Data.SetBoolean("I", Invincible);
			Data.SetInt64("S", Score);

			if (PrimaryWeapon != null)
				Data.SetSection("W1", PrimaryWeapon.SaveState());

			if (SecondaryWeapon != null)
				Data.SetSection("W2", SecondaryWeapon.SaveState());

			return Data;
			}
		}
	}
