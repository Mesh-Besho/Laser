using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MeshBesho.MonoQB;
using MeshBesho.MonoQB.Blocks;
using MeshBesho.MonoQB.Music;
using MeshBesho.MonoQB.Sound;
using MeshBesho.MonoQB.Storage;
using MeshBesho.MonoQB.Storage.Save;
using MeshBesho.MonoQB.Input;
using Laser.Helpers;

using ButtonState = MeshBesho.MonoQB.Input.ButtonState;

namespace Laser
	{
	public class LaserGame : MqbGame
		{
		public static readonly Random Chaos = new Random();

		private Int32 _DebugActivateStage;
		private Int32 _DebugActivateTimer;

		internal GameOptions Options { get; }
		internal Scoreboard Scoreboard { get; private set; }

		public SpriteFont GameFont { get; private set; }
		public SpriteFont EgaFont { get; private set; }
		public SpriteFont EgaBoldFont { get; private set; }
		public SpriteFont EgaItalicFont { get; private set; }
		public SpriteFont EgaBoldItalicFont { get; private set; }
		internal RenderLayer Overlay { get; private set; }

		private SaveFile _RecoverySave;

		/// <summary>
		/// Create a new Laser game controller.
		/// </summary>
		public LaserGame()
			: base("Mesh Besho", "Laser")
			{
			Content.RootDirectory = "Content";

			Content.AddDynamicForClassic("Graphics/Title");
			Content.AddDynamicForClassic("Levels/L1Back");
			Content.AddDynamicForClassic("Levels/L2Back");
			Content.AddDynamicForClassic("Levels/L1Title");
			Content.AddDynamicForClassic("Levels/L2Title");
			Content.AddDynamicForClassic("Levels/L3Title");
			Content.AddDynamicForClassic("Levels/L4Title");
			Content.AddDynamicForClassic("Levels/L5Title");
			Content.AddDynamicForClassic("Levels/L6Title");
			Content.AddDynamicForClassic("Levels/L7Title");
			Content.AddDynamicForClassic("Levels/L9Title");
			Content.AddDynamicForClassic("Levels/L14Title");

			Options = new GameOptions(this);
			Scoreboard = new Scoreboard(this);

			Options.Saved += Content.ReloadDynamic;

			DesiredFps = 30d;
			}

		protected override void OnInitialize()
			{
			Options.Load();
			Scoreboard.Load();

			FullScreen = Options.DisplayFullScreen;

			MusicManager.Volume = Options.SoundVolumeMusic;
			MusicManager.PlaybackStarted += MusicManager_PlaybackStarted;

			SoundManager.Volume = Options.SoundVolumeEffects;
			SoundManager.CreateChannel("Explosion", priorityDegrades: true);

			Window.Title = "LASER";
			Window.AllowUserResizing = true;
			Overlay = CreateRenderLayer();
			}

		protected override void LoadContent()
			{
			SystemFont = Content.Load<SpriteFont>("SystemFont");
			GameFont = FontHelper.LoadDqbFont(GraphicsDevice, StorageManager.Assets.GetFile("HITECH.fnt"));

			var EgaFontBytes = StorageManager.Assets.GetFile("EGA.fnt").ReadAll();
			EgaFont = FontHelper.LoadFonFont(GraphicsDevice, EgaFontBytes);
			EgaBoldFont = FontHelper.LoadFonFont(GraphicsDevice, EgaFontBytes, bold: true);
			EgaItalicFont = FontHelper.LoadFonFont(GraphicsDevice, EgaFontBytes, italic: true);
			EgaBoldItalicFont = FontHelper.LoadFonFont(GraphicsDevice, EgaFontBytes, bold: true, italic: true);

			var VgaPalette = ColorHelper.LoadDqbPalette(StorageManager.Assets.GetFile("Palette00.pal"));
			ColorHelper.Initialize(VgaPalette);

#if !ANDROID
			var DefaultCursor = Content.Load<Texture2D>("CursorDefault");
			SetMouseCursor(DefaultCursor, 0, 0);
#endif
			}

		protected override CodeBlock[] GetInitialBlocks()
			{
			var InitialBlocks = new List<CodeBlock>();

			try { _RecoverySave = OpenSaveSlot(SaveFileSlot.Auto, FileAccess.Read); }
			catch { _RecoverySave = null; }

			// If we have a recovered session, skip logos etc
			if (_RecoverySave == null)
				{
				InitialBlocks.Add(new BlackPauseCodeBlock(this, TimeSpan.FromSeconds(1)));
				InitialBlocks.Add(Options.IsStrictClassicMode ? new LogoClassicCodeBlock(this) : new LogoModernCodeBlock(this));
				}

			// Always proceed to menu
			InitialBlocks.Add(new MainMenuCodeBlock(this));

			return InitialBlocks.ToArray();
			}

		protected override void OnStarting()
			{
			base.OnStarting();

			// If we have a recovered session, resume it immediately as a child of the menu
			if (_RecoverySave != null)
				{
				using (_RecoverySave)
					{
					var RecoveredBlock = LevelCodeBlock.Load(this, _RecoverySave);
					((ICodeBlockScheduler)this).ScheduleChild(RecoveredBlock);
					}
				
				_RecoverySave = null;
				}
			}

		protected override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			if (Input.GetButton(Keys.F12).State == ButtonState.Pressing)
				SaveScreenshot();

			if (Input.GetButton(Keys.F2).State == ButtonState.Pressing)
				DebugMode = !DebugMode;

#if ANDROID
			if (_DebugActivateTimer > 0)
				_DebugActivateTimer--;

			if (_DebugActivateTimer == 0)
				_DebugActivateStage = 0;

			if (_DebugActivateStage == 0 && Input.GetButton(MouseButtons.Primary).IsPressing && MousePosition.X > 280 && MousePosition.Y > 160)
				{
				_DebugActivateStage = 1;
				_DebugActivateTimer = 30;
				}

			else if (_DebugActivateStage == 1 && Input.GetButton(MouseButtons.Primary).IsPressing && MousePosition.X < 40 && MousePosition.Y < 40)
				{
				_DebugActivateStage = 2;
				_DebugActivateTimer = 30;
				}

			else if (_DebugActivateStage == 2 && Input.GetButton(MouseButtons.Secondary).IsPressing)
				{
				DebugMode = !DebugMode;
				_DebugActivateStage = 0;
				}
#endif

			if (Input.GetButton(Keys.LeftAlt).IsDown && Input.GetButton(Keys.Enter).IsPressing)
				{
				FullScreen = (Options.DisplayFullScreen = !Options.DisplayFullScreen);
				Options.Save();
				}
			}

		private void MusicManager_PlaybackStarted(MusicSong song)
			{
			if (Options.SoundShowMusicCredits)
				{
				Overlay.DestroyEntities<MusicCreditEntity>();
				Overlay.AddEntity(new MusicCreditEntity(Overlay, this, song));
				}
			}

		protected override void NotifyExiting()
			{
			// If we're exiting whilst a level block is still active, it's probably unexpected. Try to autosave.

			if (CurrentBlock is LevelCodeBlock levelBlock)
				levelBlock.AutoSave();
			}

		internal SaveFile OpenSaveSlot(SaveFileSlot slot, FileAccess access)
			{
			var FilePath = GetSaveFilePath(slot);

			if (access == FileAccess.Read && !FilePath.Exists)
				return null;

			return new SaveFile(FilePath, access);
			}

		internal void DeleteSaveSlot(SaveFileSlot slot)
			{
			var FilePath = GetSaveFilePath(slot);
			try { FilePath.Delete(); }
			catch { /* Ignore */ }
			}

		private StorageFile GetSaveFilePath(SaveFileSlot slot)
			{
			var FileName = slot == SaveFileSlot.Quick ? "QuickSave.dat" : "AutoSave.dat";
			return StorageManager.UserData.GetFile(FileName);
			}
		}
	}
