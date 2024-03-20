using System;

namespace Laser
	{
	internal class GameOptions
		{
		public GameOptions()
			{
			MouseStyle = MouseStyles.Cursor | MouseStyles.Crosshair;
			Difficulty = DifficultyLevel.Easy;
			}

		public MouseStyles MouseStyle { get; set; }
		public Boolean IsMouseCrosshairEnabled => MouseStyle.HasFlag(MouseStyles.Crosshair);
		public Boolean IsMouseCursorEnabled => MouseStyle.HasFlag(MouseStyles.Cursor);

		public DifficultyLevel Difficulty { get; set; }

		public Boolean ShowTrainingLevel => false;

		public Int32 InitialRocketAmmo => 3;

		public Int32 MaxHealth
			{
			get
				{
				if (Difficulty == DifficultyLevel.Hard)
					return 500;

				if (Difficulty == DifficultyLevel.Medium)
					return 750;

				return 1000;
				}
			}

		public Int32 MaxMachineGunAmmo
			{
			get
				{
				if (Difficulty == DifficultyLevel.Hard)
					return 50;

				if (Difficulty == DifficultyLevel.Medium)
					return 75;

				return 100;
				}
			}

		public Int32 MaxRocketAmmo => 20;

		public Boolean CheatStartWithMachineGun { get; set; } = true;
		public Int32? CheatStartAtLevel { get; set; } = 0;

		public Single SoundVolumeEffects => 0.2f;
		}
	}
