using System;

namespace Laser
	{
	internal class SessionPlayer
		{
		public Session Session { get; }
		public LaserGame Game => Session.Game;

		public Int32 Health { get; set; }
		public Int32 HealthTarget { get; set; }

		public Int32 Score { get; set; }

		public SessionWeapon PrimaryWeapon { get; set; }
		public SessionWeapon SecondaryWeapon { get; set; }

		public SessionPlayer(Session session)
			{
			Session = session;

			Health = HealthTarget = Game.Options.MaxHealth;
			}

		/// <summary>
		/// Adjust <see cref="Health"/> towards <see cref="HealthTarget"/> by at most <paramref name="step"/>.
		/// </summary>
		/// <param name="step">Maximum change to <see cref="Health"/> allowed.</param>
		/// <returns>Player's health after any adjustment applied.</returns>
		public Int32 ApplyHealthTarget(Int32 step)
			{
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

		internal static SessionPlayer LoadFrom(Session session, SaveFile file)
			{
			var Result = new SessionPlayer(session);
			Result.Load(file);
			return Result;
			}

		private void Load(SaveFile file)
			{
			Health = file.ReadInt32();
			HealthTarget = file.ReadInt32();
			Score = file.ReadInt32();

			PrimaryWeapon = file.ReadBoolean() ? SessionWeapon.LoadFrom(this, file) : null;
			SecondaryWeapon = file.ReadBoolean() ? SessionWeapon.LoadFrom(this, file) : null;
			}

		internal void Save(SaveFile file)
			{
			file.WriteInt32(Health);
			file.WriteInt32(HealthTarget);
			file.WriteInt32(Score);

			file.WriteBoolean(PrimaryWeapon != null);
			PrimaryWeapon?.Save(file);

			file.WriteBoolean(SecondaryWeapon != null);
			SecondaryWeapon?.Save(file);
			}
		}
	}
