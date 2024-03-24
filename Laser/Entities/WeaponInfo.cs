using System;

namespace Laser.Entities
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
    	}
	}
