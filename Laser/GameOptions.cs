using System;
using System.IO;
using System.Text.Json;

namespace Laser
	{
	internal class GameOptions
		{
		public GameOptions()
			{
			MouseStyle = MouseStyles.Cursor | MouseStyles.Crosshair;
			Difficulty = DifficultyLevel.Easy;
			}

		/// <summary>
		/// Enable strict classic mode, with all original bugs. False enables bug fixes.
		/// </summary>
		public Boolean IsStrictClassicMode { get; set; }

		public DifficultyLevel Difficulty { get; set; }

		public MouseStyles MouseStyle { get; set; }
		public Boolean IsMouseCrosshairEnabled => MouseStyle.HasFlag(MouseStyles.Crosshair);
		public Boolean IsMouseCursorEnabled => MouseStyle.HasFlag(MouseStyles.Cursor);

		public Boolean ShowTrainingLevel => Difficulty == DifficultyLevel.Easy;

		public Int32 InitialRocketAmmo => Difficulty switch
			{
			DifficultyLevel.Hard => 1,
			DifficultyLevel.Medium => 3,
			_ => 5
			};

		public Int32 MaxHealth => Difficulty switch
			{
			DifficultyLevel.Hard => 500,
			DifficultyLevel.Medium => 750,
			_ => 1000
			};

		public Int32 MaxMachineGunAmmo => Difficulty switch
			{
			DifficultyLevel.Hard => 50,
			DifficultyLevel.Medium => 75,
			_ => 100
			};

		public Int32 MaxRocketAmmo => 20;

		public Boolean CheatStartWithMachineGun { get; set; } = true;
		public Int32? CheatStartAtLevel { get; set; } = null;

		public Single SoundVolumeEffects => 0.3f;
		public Single SoundVolumeMusic => 0.2f;
		public Boolean SoundShowMusicCredits { get; set; } = true;

		internal Int32 GetStartLevel()
			{
			return CheatStartAtLevel ?? (ShowTrainingLevel ? 0 : 1);
			}

		#region Load(), Save(), {FileData}

		internal void Load()
			{
			FileData Data;

			try
				{
				var FilePath = Path.Combine(Platform.GetUserDataPath(), "settings.json");

				if (!File.Exists(FilePath))
					return;

				using (var file = File.OpenRead(FilePath))
					Data = JsonSerializer.Deserialize<FileData>(file);
				}

			catch { return; }

			Load(Data);
			}

		private void Load(FileData data)
			{
			IsStrictClassicMode = data.ClassicMode;
			Difficulty = data.Difficulty;
			MouseStyle = data.MouseStyle;
			}

		internal void Save()
			{
			var Data = new FileData
				{
				ClassicMode = IsStrictClassicMode,
				Difficulty = Difficulty,
				MouseStyle = MouseStyle
				};

			Save(Data);
			}

		private void Save(FileData data)
			{ 
			var FilePath = Path.Combine(Platform.GetUserDataPath(), "settings.json");

			using (var file = File.OpenWrite(FilePath))
				JsonSerializer.Serialize(file, data);
			}

		private class FileData
			{
			public Boolean ClassicMode { get; set; }
			public DifficultyLevel Difficulty { get; set; }
			public MouseStyles MouseStyle { get; set; }
			}

		#endregion
		}
	}
