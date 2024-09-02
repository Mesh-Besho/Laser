using System;
using MeshBesho.MonoQB.Storage.Save;

namespace Laser
	{
	internal class SessionWeapon
		{
		public static readonly Guid TypeId = Guid.Parse("9CFD5B97-B326-44EB-9B42-1C2ECCEDE1C4");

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

		public SessionWeapon(SessionPlayer player, WeaponType type, Int32? ammo = default)
			: this(player)
			{
			Type = type;
			Ammo = ammo ?? WeaponInfo.GetInitialAmmo(type, Game.Options);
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

		internal SaveFileSection SaveState()
			{
			var Data = new SaveFileSection(TypeId);

			Data.SetByte("T", (Byte)Type);
			Data.SetInt32("A", Ammo);
			Data.SetInt32("AM", MaxAmmo);

			return Data;
			}

		internal static SessionWeapon LoadState(SessionPlayer sessionPlayer, SaveFileSection data)
			{
			var Result = new SessionWeapon(sessionPlayer);
			Result.LoadState(data);
			return Result;
			}

		private void LoadState(SaveFileSection data)
			{
			Type = (WeaponType)data.GetByte("T");
			Ammo = data.GetInt32("A");
			MaxAmmo = data.GetInt32("AM");
			}
		}
	}
