using System;

namespace Laser.Entities
	{
    internal struct WeaponInfo
    	{
        public string Name { get; }
        public int AmmoCurrent { get; } = 0;
        public int AmmoMax { get; } = 0;
        public bool HasAmmo { get; } = false;

        public WeaponInfo(string name)
        	{
            Name = name;
        	}

        public WeaponInfo(string name, int ammoCurrent, int ammoMax)
            : this(name)
        	{
            HasAmmo = true;
            AmmoCurrent = ammoCurrent;
            AmmoMax = ammoMax;
        	}
    	}
	}
