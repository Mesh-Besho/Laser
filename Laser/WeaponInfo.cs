using System;

namespace Laser
	{
    internal struct WeaponInfo
    	{
        public String Name { get; }
        public Int32 AmmoCurrent { get; } = 0;
        public Int32 AmmoMax { get; } = 0;
        public Boolean HasAmmo { get; } = false;

        public WeaponInfo(String name)
        	{
            Name = name;
        	}

        public WeaponInfo(String name, Int32 ammoCurrent, Int32 ammoMax)
            : this(name)
        	{
            HasAmmo = true;
            AmmoCurrent = ammoCurrent;
            AmmoMax = ammoMax;
        	}

		internal static Boolean RequiresAmmo(WeaponType type) => type != WeaponType.Laser;

		internal static Int32 GetInitialAmmo(WeaponType type, GameOptions options)
			{
			switch (type)
				{
				case WeaponType.Laser:
					return -1;

				case WeaponType.Rocket:
					return options.InitialRocketAmmo;

				default:
					return GetMaxAmmo(type, options);
				}
			}

		internal static Int32 GetMaxAmmo(WeaponType type, GameOptions options)
			{
			switch (type)
				{
				case WeaponType.Laser:
					return -1;

				case WeaponType.MachineGun:
					return options.MaxMachineGunAmmo;

				case WeaponType.Rocket:
					return options.MaxRocketAmmo;

				default:
					return 0;
				}
			}

		internal static WeaponInfo Create(SessionWeapon weapon)
			{
			var Name = GetName(weapon.Type);

			if (RequiresAmmo(weapon.Type))
				return new WeaponInfo(Name, weapon.Ammo, weapon.MaxAmmo);

			return new WeaponInfo(Name);
			}

		private static String GetName(WeaponType type)
			{
			switch (type)
				{
				case WeaponType.MachineGun:
					return "Machine Gun";

				default:
					return type.ToString();
				}
			}
		}
	}
