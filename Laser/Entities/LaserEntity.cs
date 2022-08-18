using Microsoft.Xna.Framework.Graphics;
using System;

namespace Laser.Entities
	{
	internal class LaserEntity : TargetEntity
		{
		public new LaserType Type { get; set; }
		public Int32 ChargeMax { get; set; }
		public Int32 Charge { get; set; }
		public Int32 Damage { get; set; }

		public LaserEntity(LevelBlock level, NewLaserLevelInstruction instruction)
			: base(level)
			{
			Type = instruction.Type;

			if (Type == LaserType.Red)
				{
				HitPoints = 3;
				ChargeMax = 64;
				Damage = 100;
				}

			else if (Type == LaserType.Blue)
				{
				HitPoints = 5;
				ChargeMax = 64;
				Damage = 300;
				}

			else if (Type == LaserType.Red)
				{
				HitPoints = 20;
				ChargeMax = 20;
				Damage = 30;
				}

			Sprite = new Sprite(Manager.Content.Load<Texture2D>("Laser"));
			Sprite.SetOriginCenter();
			Position = level.GetStartPosition(instruction.Offset, Sprite);
			}
		}
	}
