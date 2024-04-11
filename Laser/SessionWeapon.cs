using System;

namespace Laser
	{
	internal class SessionWeapon
		{
		public SessionPlayer Player { get; }
		public Session Session => Player.Session;
		public LaserGame Game => Player.Session.Game;

		public WeaponType Type { get; private set; }
		public Int32 Ammo { get; private set; }
		public Int32 MaxAmmo { get; private set; }
		public Boolean RequiresAmmo => MaxAmmo != -1;

		private SessionWeapon(SessionPlayer player)
			{
			Player = player;
			}

		public SessionWeapon(SessionPlayer player, WeaponType type)
			: this(player)
			{
			Type = type;
			Ammo = WeaponInfo.GetInitialAmmo(type, Game.Options);
			MaxAmmo = WeaponInfo.GetMaxAmmo(type, Game.Options);
			}

		internal Int32 AdjustAmmo(Int32 value)
			{
			Ammo += value;

			if (Ammo < 0)
				Ammo = 0;

			else if (Ammo > MaxAmmo)
				Ammo = MaxAmmo;

			return Ammo;
			}

		internal void SetAmmo(Int32 value)
			{
			if (!RequiresAmmo)
				return;

			Ammo = Math.Clamp(value, 0, MaxAmmo);
			}

		internal WeaponInfo GetInfo() => WeaponInfo.Create(this);

		internal void Save(SaveFile file)
			{
			file.WriteByte((Byte)Type);
			file.WriteInt32(Ammo);
			file.WriteInt32(MaxAmmo);
			}

		internal static SessionWeapon LoadFrom(SessionPlayer sessionPlayer, SaveFile file)
			{
			var Result = new SessionWeapon(sessionPlayer);
			Result.Load(file);
			return Result;
			}

		private void Load(SaveFile file)
			{
			Type = (WeaponType)file.ReadByte();
			Ammo = file.ReadInt32();
			MaxAmmo = file.ReadInt32();
			}
		}
	}
