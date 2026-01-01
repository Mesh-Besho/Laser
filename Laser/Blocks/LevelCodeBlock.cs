using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MeshBesho.MonoQB.Entities;
using MeshBesho.MonoQB.Blocks;
using MeshBesho.MonoQB.Graphics;
using MeshBesho.MonoQB.Music;
using Laser.Entities;
using Laser.Levels;

using HardwareButton = MeshBesho.MonoQB.Input.HardwareButton;
using MeshBesho.MonoQB.Storage.Save;

namespace Laser
	{
	internal class LevelCodeBlock : EntitiesCodeBlock, IEntityLoadContext
		{
		public static readonly Guid TypeId = Guid.Parse("D606C865-2040-4AFC-A481-D4F5E18CF977");

		public const Int32 LayerBackgroundBack = 000;
		public const Int32 LayerBackgroundFront = 001;
		public const Int32 LayerTargets = 010;
		public const Int32 LayerExplosion = 011;
		public const Int32 LayerWeapon = 020;
		public const Int32 LayerText = 070;
		public const Int32 LayerMouse = 100;
		public const Int32 LayerPauseOverlay = 110;

		public new LaserGame Game => (LaserGame)base.Game;

		public Session Session { get; }
		public Int32 LevelNumber => Session.LevelNumber;
		public MovementDirection Movement => _SuspendFile ? MovementDirection.Stopped : _Movement;
		private MovementDirection _Movement;

		private ContentManager _Content;
		private MouseCrosshairEntity _Mouse;
		private HudEntity _Hud;
		private PlayerEntity _Player;

		private Boolean _SuppressTitleCard;
		private Boolean _Paused;
		private Boolean _Started;
		private PauseOverlayEntity _PauseOverlay;

		private Texture2D _Background;
		private Texture2D _Foreground;
		private LevelScript _Script;
		private LevelScriptReader _Reader;
		private Boolean _SuspendFile;

		private MusicSong _Music;
		private MusicPlayer _MusicPlayer;

		private Int32 _BackgroundScrollX;
		private Int32 _BackgroundScrollY;

		private TextEntity _Text;
		private Int32 _TextTtl;

		public LevelCodeBlock(LaserGame game, Session session)
			: base(game)
			{
			_Content = game.Content;

			Session = session;
			_Background = LevelNumber > 0 && LevelNumber < 6 ? game.Content.Load<Texture2D>("Extracted07") : null;
			_Foreground = game.Content.Load<Texture2D>($"Levels/L{LevelNumber}Back");
			_Music = LoadMusic(LevelNumber);

			AddEntity(_Player = new PlayerEntity(this, session.LocalPlayer));
			AddEntity(_Hud = new HudEntity(this));
			AddEntity(_Mouse = new MouseCrosshairEntity(this));

			var _ScriptFile = Game.StorageManager.Assets.GetFile($"Levels/L{LevelNumber}.lvl");
			using (var scriptStream = _ScriptFile.OpenRead())
				{
				_Script = new LevelScript(scriptStream, game.Options.IsStrictClassicMode);
				_Reader = new LevelScriptReader(_Script);
				}
			}

		private MusicSong LoadMusic(Int32 LevelNumber)
			{
			// Try to load music for this level. If there is none, try to fall back to level 0 music.
			try { return Game.MusicManager.Load($"L{LevelNumber}Music"); }
			catch { return LevelNumber != 0 ? LoadMusic(0) : null; }
			}

		public override String ToString() => $"Level({LevelNumber})";

		protected override void OnStart()
			{
			base.OnStart();

			if (_SuppressTitleCard)
				return;

			ScheduleChild(new TitleCardCodeBlock(Game, LevelNumber));
			}

		public override CodeBlockMouseMode MouseMode => _Paused ? CodeBlockMouseMode.SystemCursor : CodeBlockMouseMode.Captured;

		/// <summary>
		/// Whether the current level is a 'classic' level from the original game. Not the same as <see cref="GameOptions.IsStrictClassicMode"/>!
		/// </summary>
		// Currently all levels are classic
		internal Boolean IsClassic => true;

		internal void Quit()
			{
			Finish();
			}

		internal void Pause()
			{
			if (_Paused)
				return;

			AddEntity(_PauseOverlay = new PauseOverlayEntity(this));
			_Paused = true;

			_MusicPlayer?.FadeOut(500);
			}

		internal void Unpause()
			{
			if (!_Paused)
				return;

			_PauseOverlay.Finish();
			_PauseOverlay = null;
			_Paused = false;

			_MusicPlayer?.FadeIn(500);
			}

		protected override void Update(GameTime gameTime)
			{
			if (!_Started)
				{
				_Started = true;
				_MusicPlayer = Game.MusicManager.Play(_Music, crossfadeDuration: 500);
				}

			if (Game.Input.GetButton(Keys.Escape).IsPressing || Game.Input.GetButton(HardwareButton.Back).IsPressing)
				{
				if (!_Paused)
					Pause();

				else
					Unpause();
				}

			if (_Paused)
				{
				_PauseOverlay.InvokeUpdate(gameTime);
				return;
				}

			if (!UpdateInput())
				return;

			if (!_SuspendFile)
				{
				UpdateProcessFile();

				if (IsFinished)
					return;
				}

			// Destroy any expired message text
			if (_TextTtl > 0 && --_TextTtl == 0)
				_Text?.Finish();

			base.Update(gameTime);
			}

		private Boolean UpdateInput()
			{
			if (Game.Input.GetButton(Keys.F5).IsPressing)
				QuickSave();

			else if (Game.Input.GetButton(Keys.F9).IsPressing)
				{
				QuickLoad();
				return false;
				}

			else if (Game.DebugMode)
				{
				if (Game.Input.GetButton(Keys.D1).IsPressing)
					_Player.GivePrimaryWeapon(new LaserWeaponEntity(this, new SessionWeapon(_Player.Player, WeaponType.Laser)));

				else if (Game.Input.GetButton(Keys.D2).IsPressing)
					_Player.GivePrimaryWeapon(new MachineGunWeaponEntity(this, new SessionWeapon(_Player.Player, WeaponType.MachineGun)));

				else if (Game.Input.GetButton(Keys.D3).IsPressing)
					_Player.GiveSecondaryWeapon(new RocketWeaponEntity(this, new SessionWeapon(_Player.Player, WeaponType.Rocket, ammo: 1)));

				else if (Game.Input.GetButton(Keys.I).IsPressing)
					_Player.Player.Invincible = !_Player.Player.Invincible;

				else if (Game.Input.GetButton(Keys.H).IsPressing)
					{
					_Player.Player.HealthTarget = Game.Options.MaxHealth;
					_Player.Player.Health = Game.Options.MaxHealth;
					}

				else if (Game.Input.GetButton(Keys.X).IsPressing)
					_Player.Die();

				else if (Game.Input.GetButton(Keys.S).IsPressing)
					{
					OnLevelFinished();
					return false;
					}

				else if (Game.Input.GetButton(Keys.W).IsPressing)
					{
					Session.LevelNumber = 15;
					OnLevelFinished();
					return false;
					}

				else if (Game.Input.GetButton(Keys.Scroll).IsPressing)
					_SuspendFile = !_SuspendFile;

				else if (Game.Input.GetButton(Keys.D0).IsPressing)
					_Player.Player.AdjustScore(5000);
				}

			return true;
			}

		private void UpdateProcessFile()
			{
			if (!_Reader.Advance(out var command))
				{
				OnLevelFinished();
				return;
				}

			if (command is MoveLevelInstruction moveInstruction)
				_Movement = moveInstruction.Direction;

			else if (command is WriteLevelInstruction writeInstruction)
				{
				_Text?.Finish();

				AddEntity(_Text = new TextEntity(this, writeInstruction.Text, new Vector2(-1, -1), Game.GameFont, writeInstruction.Color, effect3D: true));
				_TextTtl = writeInstruction.Duration;
				}

			else if (command is NewTargetLevelInstruction newTargetInstruction)
				{
				switch (newTargetInstruction.Type)
					{
					case TargetType.Normal:
						AddEntity(new TargetEntity(this, newTargetInstruction));
						break;

					case TargetType.MachineGun:
						AddEntity(new MachineGunPowerUpEntity(this, newTargetInstruction));
						break;

					case TargetType.Rocket:
						AddEntity(new RocketPowerUpEntity(this, newTargetInstruction));
						break;

					case TargetType.Health:
						AddEntity(new HealthPowerUpEntity(this, newTargetInstruction));
						break;

					default:
						throw new Exception($"Unknown type parameter for {NewTargetLevelInstruction.CommandString} instruction");
					}
				}

			else if (command is NewLaserLevelInstruction newLaserInstruction)
				{
				var Target = new LaserEntity(this, newLaserInstruction);
				AddEntity(Target);
				}

			if (Movement == MovementDirection.Up)
				_BackgroundScrollY++;

			else if (Movement == MovementDirection.Down)
				_BackgroundScrollY--;

			else if (Movement == MovementDirection.Left)
				_BackgroundScrollX++;

			else if (Movement == MovementDirection.Right)
				_BackgroundScrollX--;

			if (_BackgroundScrollX < 0)
				_BackgroundScrollX += 320;

			else if (_BackgroundScrollX >= 320)
				_BackgroundScrollX -= 320;

			if (_BackgroundScrollY < 0)
				_BackgroundScrollY += 200;

			else if (_BackgroundScrollY >= 200)
				_BackgroundScrollY -= 200;
			}

		internal Vector2 GetStartPosition(Int32 offset, Sprite sprite = null) => GetStartPosition(Movement, offset, sprite);

		internal Vector2 GetStartPosition(MovementDirection direction, Int32 offset, Sprite sprite = null)
			{
			if (direction == MovementDirection.Up)
				return new Vector2(offset, 0 - (sprite?.Size.Y ?? 0) + (sprite?.Origin.Y ?? 0));

			if (direction == MovementDirection.Down)
				return new Vector2(offset, 200 - 1 + (sprite?.Origin.Y ?? 0));

			if (direction == MovementDirection.Left)
				return new Vector2(0 - (sprite?.Size.X ?? 0) + (sprite?.Origin.X ?? 0), offset);

			if (direction == MovementDirection.Right)
				return new Vector2(320 - 1 + (sprite?.Origin.X ?? 0), offset);

			throw new ArgumentOutOfRangeException(nameof(direction));
			}

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
			{
			var ViewSize = graphicsDevice.Viewport.Bounds.Size;

			if (_Background != null)
				spriteBatch.Draw(_Background, graphicsDevice.Viewport.Bounds, Color.White);

			spriteBatch.Draw(_Foreground, new Rectangle(_BackgroundScrollX, _BackgroundScrollY, ViewSize.X, ViewSize.Y), Color.White);
			spriteBatch.Draw(_Foreground, new Rectangle(_BackgroundScrollX - ViewSize.X, _BackgroundScrollY, ViewSize.X, ViewSize.Y), Color.White);
			spriteBatch.Draw(_Foreground, new Rectangle(_BackgroundScrollX, _BackgroundScrollY - ViewSize.Y, ViewSize.X, ViewSize.Y), Color.White);
			spriteBatch.Draw(_Foreground, new Rectangle(_BackgroundScrollX - ViewSize.X, _BackgroundScrollY - ViewSize.Y, ViewSize.X, ViewSize.Y), Color.White);

			base.Draw(graphicsDevice, spriteBatch, gameTime);
			}

		internal PlayerEntity GetPlayer() => _Player;

		internal void OnPlayerDie(PlayerEntity playerEntity)
			{
			playerEntity.Player.ScoreFlags |= ScoreboardEntryFlags.Died;
			Finish(new DeathCodeBlock(Game, Session));
			}

		internal void OnLevelFinished()
			{
			if (LevelNumber == 15)
				{
				OnGameFinished();
				return;
				}

			Session.LevelNumber++;
			Finish(new LevelCodeBlock(Game, Session));
			}

		private void OnGameFinished()
			{
			_Player.Player.ScoreFlags |= ScoreboardEntryFlags.CompletedGame;
			Finish(new WinCodeBlock(Game, Session));
			}

		protected override void OnStop()
			{
			_MusicPlayer?.Stop();

			Game.DeleteSaveSlot(SaveFileSlot.Auto);
			base.OnStop();
			}

		#region QuickSave / QuickLoad

		private void QuickSave()
			{
			using (var file = Game.OpenSaveSlot(SaveFileSlot.Quick, FileAccess.Write))
				Save(file);
			}

		private void QuickLoad()
			{
			using (var file = Game.OpenSaveSlot(SaveFileSlot.Quick, FileAccess.Read))
				{
				var LoadedBlock = Load(Game, file);
				Finish(LoadedBlock);
				}
			}

		internal void AutoSave()
			{
			using (var file = Game.OpenSaveSlot(SaveFileSlot.Auto, FileAccess.Write))
				Save(file);
			}

		/// <summary>
		/// Save the current state of the game to a save file.
		/// </summary>
		/// <param name="file"></param>
		public void Save(SaveFile file)
			{
			file.SetSection("Session", Session.SaveState());
			file.SetSection("Level", SaveState());
			file.Commit();
			}

		/// <summary>
		/// Load a level block with previously saved game state.
		/// </summary>
		/// <param name="game"></param>
		/// <param name="file"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public static LevelCodeBlock Load(LaserGame game, SaveFile file)
			{
			if (!file.TryGetSection("Session", out var sessionSection))
				throw new Exception("Corruped save file");

			var LoadedSession = Session.LoadState(game, sessionSection);

			if (!file.TryGetSection("Level", out var levelSection))
				throw new Exception("Corruped save file");

			var LoadedBlock = new LevelCodeBlock(game, LoadedSession) { _SuppressTitleCard = true };

			LoadedBlock.LoadState(levelSection);
			return LoadedBlock;
			}

		private SaveFileSection SaveState()
			{
			var Data = new SaveFileSection(TypeId);

			Data.SetInt32("BX", _BackgroundScrollX);
			Data.SetInt32("BY", _BackgroundScrollY);
			Data.SetInt32("M", (Int32)_Movement);

			Data.SetSection("LR", _Reader.SaveState());

			Data.SetSectionArray("E", SaveEntities(SaveStateFilterEntity));

			if (_Text != null)
				{
				Data.SetSection("Te", _Text.SaveState());
				Data.SetInt32("TeTTL", _TextTtl);
				}

			return Data;
			}

		private Boolean SaveStateFilterEntity(Entity entity)
			{
			if (ReferenceEquals(entity, _Hud))
				return false;

			if (ReferenceEquals(entity, _Player))
				return false;

			if (ReferenceEquals(entity, _Text))
				return false;

			return true;
			}

		private void LoadState(SaveFileSection data)
			{
			// Level number and assets are already loaded 

			_BackgroundScrollX = data.GetInt32("BX");
			_BackgroundScrollY = data.GetInt32("BY");
			_Movement = (MovementDirection)data.GetInt32("M");

			_Reader.LoadState(data.GetSection("LR"));

			LoadEntities(data.GetSectionArray("E"), this);

			if (data.TryGetSection("Te", out var textSection))
				{
				_Text = new TextEntity(textSection, this);
				_TextTtl = data.GetInt32("TeTTL");
				AddEntity(_Text);
				}
			}

		Entity IEntityLoadContext.CreateObject(SaveFileSection data, IEntityLoadContext loadContext)
			{
			return data.TypeId switch
				{
				var value when value == typeof(TargetEntity).GUID => new TargetEntity(data, loadContext),
				var value when value == typeof(LaserEntity).GUID => new LaserEntity(data, loadContext),
				var value when value == typeof(TextEntity).GUID => new TextEntity(data, loadContext),
				_ => throw new Exception($"Unknown entity type ID '{data.TypeId}'")
				};
			}

		private Object LoadStateResolveDependency(Type type, Guid guid)
			{
			if (type == typeof(LevelCodeBlock) || type == typeof(IEntityManager))
				return this;

			if (type == typeof(LaserGame))
				return Game;

			return null;
			}

		#endregion
		}
	}
