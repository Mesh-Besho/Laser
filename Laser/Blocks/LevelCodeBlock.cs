using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Laser.Entities;
using Laser.Helpers;
using Laser.Levels;

namespace Laser
	{
	internal class LevelCodeBlock : EntitiesCodeBlock
		{
		public const Int32 LayerBackgroundBack =	000;
		public const Int32 LayerBackgroundFront =	001;
		public const Int32 LayerTargets =			010;
		public const Int32 LayerExplosion =			011;
		public const Int32 LayerWeapon =			020;
		public const Int32 LayerText =				070;
		public const Int32 LayerMouse =				100;
		public const Int32 LayerPauseOverlay =		110;

		public Session Session { get; }
		public Int32 LevelNumber { get; }
		public MovementDirection Movement => _SuspendFile ? MovementDirection.Stopped : _Movement;
		private MovementDirection _Movement;

		private ContentManager _Content;
		private MouseCrosshairEntity _Mouse;
		private HudEntity _Hud;
		private PlayerEntity _Player;

		private Boolean _Paused;
		private PauseOverlayEntity _PauseOverlay;

		private Texture2D _Background;
		private Texture2D _Foreground;
		private LevelScript _Script;
		private LevelScriptReader _Reader;
		private Boolean _SuspendFile;

		private Int32 _BackgroundScrollX;
		private Int32 _BackgroundScrollY;

		private TextEntity _Text;
		private Int32 _TextTtl;

		public LevelCodeBlock(LaserGame game, Session session)
			: base(game)
			{
			_Content = game.Content;

			Session = session;
			LevelNumber = session.LevelNumber;
			_Background = LevelNumber > 0 && LevelNumber < 6 ? game.Content.Load<Texture2D>("Extracted07") : null;
			_Foreground = game.Content.Load<Texture2D>($"Levels\\L{LevelNumber}Back");

			AddEntity(_Player = new PlayerEntity(this, session.LocalPlayer));
			AddEntity(_Hud = new HudEntity(this));
			AddEntity(_Mouse = new MouseCrosshairEntity(this));

			var _ScriptPath = Path.Combine(game.Content.RootDirectory, "Levels", $"L{LevelNumber}.lvl");
			using (var scriptStream = Platform.GetAssetStream(_ScriptPath))
				{
				_Script = new LevelScript(scriptStream, game.Options.IsStrictClassicMode);
				_Reader = new LevelScriptReader(_Script);
				}
			}

		public override String ToString() => $"Level({LevelNumber})";

		protected internal override void OnStart()
			{
			base.OnStart();

			ScheduleChild(new TitleCardCodeBlock(Game, LevelNumber));
			}

		public override CodeBlockMouseMode MouseMode => _Paused ? CodeBlockMouseMode.SystemCursor : CodeBlockMouseMode.Captured;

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
			}

		internal void Unpause()
			{
			if (!_Paused)
				return;

			_PauseOverlay.Finish();
			_PauseOverlay = null;
			_Paused = false;
			}

		internal override void Update(GameTime gameTime)
			{
			if (Game.Input.GetButton(Keys.Escape).State == Input.ButtonState.Pressing || Game.Input.GetButton(Input.HardwareButton.Back).State == Input.ButtonState.Pressing)
				{
				if (!_Paused)
					Pause();

				else
					Unpause();
				}

			if (_Paused)
				{
				_PauseOverlay.Update(gameTime);
				return;
				}

			if (Game.Input.GetButton(Keys.F5).State == Input.ButtonState.Pressing)
				QuickSave();

			else if (Game.Input.GetButton(Keys.F9).State == Input.ButtonState.Pressing)
				{
				QuickLoad();
				return;
				}

#if DEBUG
			if (Game.Input.GetButton(Keys.M).IsDown)
				_Player.GivePrimaryWeapon(new MachineGunWeaponEntity(this, new SessionWeapon(_Player.Player, WeaponType.MachineGun)));

			if (Game.Input.GetButton(Keys.X).IsDown)
				_Player.Die();

			if(Game.Input.GetButton(Keys.S).IsDown)
				{
				OnLevelFinished();
				return;
				}

			if (Game.Input.GetButton(Keys.Scroll).State == Input.ButtonState.Pressing)
				_SuspendFile = !_SuspendFile;
#endif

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

				AddEntity(_Text = new TextEntity(this, writeInstruction.Text, new Vector2(-1, -1), Game.GameFont, writeInstruction.Color, effect3D: true) { DrawZ = LayerText });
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

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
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
			Finish(new DeathCodeBlock(Game));
			}

		internal void OnLevelFinished()
			{
			if(LevelNumber == 15)
				{
				OnGameFinished();
				return;
				}

			Session.LevelNumber++;
			Finish(new LevelCodeBlock(Game, Session));
			}

		private void OnGameFinished()
			{
			Finish();
			}

		private void QuickSave()
			{
			using (var file = Game.OpenQuickSaveSlot(FileAccess.Write))
				{
				Session.Save(file);
				Save(file);
				}
			}

		private void Save(Object file)
			{
			}

		private void QuickLoad()
			{
			using(var file = Game.OpenQuickSaveSlot(FileAccess.Read))
				{
				Session.Load(file);
				Load(file);
				}

			Finish(new LevelCodeBlock(Game, Session));
			}

		private void Load(Object file)
			{
			}
		}
	}