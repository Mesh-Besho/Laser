using System;
using System.IO;
using System.Text.Json;
using MeshBesho.MonoQB;
using MeshBesho.MonoQB.Storage;

namespace Laser
	{
	internal class GameOptions
		{
		public LaserGame Game { get; }

		private readonly IStorageRepository _Storage;

		public GameOptions(LaserGame game)
			{
			_Storage = game.Services.GetService<StorageManager>().UserData;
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

		public Boolean CheatStartWithMachineGun { get; set; } = false;
		public Int32? CheatStartAtLevel { get; set; } = null;

		public Single SoundVolumeEffects { get; set; }
		public Single SoundVolumeMusic { get; set; }
		public Boolean SoundShowMusicCredits { get; set; } = true;

		public Boolean DisplayFullScreen { get; set; } = true;

		internal Int32 GetStartLevel()
			{
			return CheatStartAtLevel ?? (ShowTrainingLevel ? 0 : 1);
			}

		#region Load(), Save(), {FileData}

		internal void Load()
			{
			FileData Data = null;

			try
				{
				var SettingsFile = _Storage.GetFile("settings.json");

				if (SettingsFile.Exists)
					using (var file = SettingsFile.OpenRead())
						Data = JsonSerializer.Deserialize<FileData>(file);
				}

			catch { Data = null; }

			finally { Data ??= new FileData(); }

			Load(Data);
			}

		private void Load(FileData data)
			{
			IsStrictClassicMode = data.ClassicMode;
			Difficulty = data.Difficulty;
			MouseStyle = data.MouseStyle;

			DisplayFullScreen = data.DisplayFullScreen;

			SoundVolumeEffects = data.SoundVolumeEffects;
			SoundVolumeMusic = data.SoundVolumeMusic;
			}

		internal void Save()
			{
			var Data = new FileData
				{
				ClassicMode = IsStrictClassicMode,
				Difficulty = Difficulty,
				MouseStyle = MouseStyle,

				DisplayFullScreen = DisplayFullScreen,

				SoundVolumeEffects = SoundVolumeEffects,
				SoundVolumeMusic = SoundVolumeMusic
				};

			Save(Data);

			Saved?.Invoke();
			}

		public event Action Saved;

		private void Save(FileData data)
			{
			var SettingsFile = _Storage.GetFile("settings.json");

			using (var file = SettingsFile.OpenWrite())
				JsonSerializer.Serialize(file, data);
			}

		private class FileData
			{
			public Boolean ClassicMode { get; set; } = false;
			public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Easy;
			public MouseStyles MouseStyle { get; set; } = MouseStyles.Cursor | MouseStyles.Crosshair;

			public Boolean DisplayFullScreen { get; set; } = true;

			public Single SoundVolumeEffects { get; set; } = 0.3f;
			public Single SoundVolumeMusic { get; set; } = 0.2f;
			}

		#endregion
		}
	}
