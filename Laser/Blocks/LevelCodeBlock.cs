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
		public const Int32 LayerPauseOverlay =		065;
		public const Int32 LayerText =				070;
		public const Int32 LayerMouse =				100;

		public Int32 LevelNumber { get; }
		public MovementDirection Movement => _SuspendFile ? MovementDirection.Stopped : _Movement;
		private MovementDirection _Movement;

		private ContentManager _Content;
		private MouseCrosshairEntity _Mouse;
		private HudEntity _Hud;
		private PlayerEntity _Player;

		private Texture2D _Background;
		private Texture2D _Foreground;
		private LevelScript _Script;
		private LevelScriptReader _Reader;
		private Boolean _SuspendFile;

		private Int32 _BackgroundScrollX;
		private Int32 _BackgroundScrollY;

		private WriteLevelInstruction _Text;
		private Int32 _TextTtl;

		private LevelCodeBlock(LaserGame game)
			: base(game)
			{
			}

		public LevelCodeBlock(LaserGame game, Int32 levelNumber)
			: this(game)
			{
			_Content = game.Content;

			LevelNumber = levelNumber;
			_Background = game.Content.Load<Texture2D>("Extracted07");
			_Foreground = game.Content.Load<Texture2D>($"Levels\\l{levelNumber}back");

			AddEntity(_Player = new PlayerEntity(this));
			AddEntity(_Hud = new HudEntity(this));
			AddEntity(_Mouse = new MouseCrosshairEntity(this));
			
			var _ScriptPath = Path.Combine(game.Content.RootDirectory, "Levels", $"l{levelNumber}.lvl");
			_Script = new LevelScript(_ScriptPath, game.Options.IsStrictClassicMode);
			_Reader = new LevelScriptReader(_Script);
			}

		public override string ToString() => $"Level({LevelNumber})";

		protected internal override void OnStart()
			{
			base.OnStart();

			ScheduleChild(new TitleCardCodeBlock(Game, LevelNumber));
			}

		public override CodeBlockMouseMode MouseMode => _Paused ? CodeBlockMouseMode.SystemCursor : CodeBlockMouseMode.Captured;

		// Currently all levels are classic
		internal Boolean IsClassic => true;

		internal override void Update(GameTime gameTime)
			{
			if (Game.Input.GetButton(Keys.P).State == Input.ButtonState.Pressing)
				_Paused = !_Paused;

			if (_Paused)
				return;

			if (Game.Input.GetButton(Keys.M).IsDown)
				_Player.GivePrimaryWeapon(new MachineGunWeaponEntity(this, _Player));

			if (Game.Input.GetButton(Keys.X).IsDown)
				_Player.Die();

			if (Game.Input.GetButton(Keys.Scroll).State == Input.ButtonState.Pressing)
				_SuspendFile = !_SuspendFile;

			if (_SuspendFile)
				goto SkipFile;

			if (!_Reader.Advance(out var command))
				{
				Finish(new LevelCodeBlock(Game, LevelNumber + 1));
				return;
				}

			if(command is MoveLevelInstruction moveInstruction)
				_Movement = moveInstruction.Direction;

			else if (command is WriteLevelInstruction writeInstruction)
				{
				_Text = writeInstruction;
				_TextTtl = writeInstruction.Duration;
				}

			else if (command is NewTargetLevelInstruction newTargetInstruction)
				{
				switch(newTargetInstruction.Type)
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

			if(_TextTtl > 0)
				{
				_TextTtl--;

				if (_TextTtl == 0)
					_Text = null;
				}

			SkipFile:

			base.Update(gameTime);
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

		private Boolean _Paused;

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
			{
			spriteBatch.Draw(_Background, graphicsDevice.Viewport.Bounds, Color.White);
			var ViewSize = graphicsDevice.Viewport.Bounds.Size;

			spriteBatch.Draw(_Foreground, new Rectangle(_BackgroundScrollX, _BackgroundScrollY, ViewSize.X, ViewSize.Y), Color.White);
			spriteBatch.Draw(_Foreground, new Rectangle(_BackgroundScrollX - ViewSize.X, _BackgroundScrollY, ViewSize.X, ViewSize.Y), Color.White);
			spriteBatch.Draw(_Foreground, new Rectangle(_BackgroundScrollX, _BackgroundScrollY - ViewSize.Y, ViewSize.X, ViewSize.Y), Color.White);
			spriteBatch.Draw(_Foreground, new Rectangle(_BackgroundScrollX - ViewSize.X, _BackgroundScrollY - ViewSize.Y, ViewSize.X, ViewSize.Y), Color.White);

			base.Draw(graphicsDevice, spriteBatch, gameTime);

			if (_Text != null)
				spriteBatch.DrawString3dCenter(Game.GameFont, _Text.Text, ColorHelper.GetCgaColor(_Text.Color));

			if (_Paused)
				{
				spriteBatch.Draw(Game.Pixel, new Rectangle(0, 0, ViewSize.X, ViewSize.Y), Color.Black * 0.5f);
				spriteBatch.DrawString3dCenter(Game.GameFont, "P A U S E D", ColorHelper.GetCgaColor(15));
				}
			}

		internal PlayerEntity GetPlayer() => _Player;

		internal void OnPlayerDie(PlayerEntity playerEntity)
			{
			Finish(new DeathCodeBlock(Game));
			}
		}
	}