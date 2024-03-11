using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Laser.Entities;
using Laser.Helpers;
using Laser.Input;
using Laser.Levels;

namespace Laser
	{
	internal class LevelBlock : CodeBlock, IEntityManager
		{
		public Int32 LevelNumber { get; }
		public MovementDirection Movement { get; private set; }

		private ContentManager _Content;
		private MouseCrosshairEntity _Mouse;
		private WeaponEntity _Weapon;

		private Texture2D _Background;
		private Texture2D _Foreground;
		private LevelScript _Script;
		private LevelScriptReader _Reader;
		
		private Int32 _BackgroundScrollX;
		private Int32 _BackgroundScrollY;

		private WriteLevelInstruction _Text;
		private Int32 _TextTtl;

		private List<Entity> _Entities;

		private LevelBlock(LaserGame game)
			: base(game)
			{
			_Entities = new List<Entity>();
			}

		public LevelBlock(LaserGame game, Int32 levelNumber)
			: this(game)
			{
			_Content = game.Content;

			LevelNumber = levelNumber;
			_Background = game.Content.Load<Texture2D>("Extracted07");
			_Foreground = game.Content.Load<Texture2D>($"Levels\\l{levelNumber}back");
			
			AddEntity(_Mouse = new MouseCrosshairEntity(this));
			//AddEntity(_Weapon = new BasicWeaponEntity(this));
			AddEntity(_Weapon = new MachineGunWeaponEntity(this));

			var _ScriptPath = Path.Combine(game.Content.RootDirectory, "Levels", $"l{levelNumber}.lvl");
			_Script = new LevelScript(_ScriptPath);
			_Reader = new LevelScriptReader(_Script);
			}

		public override Boolean ShowMouse => false;

		#region IEntityManager

		ContentManager IEntityManager.Content => _Content;

		void IEntityManager.AddEntity(Entity entity) => AddEntity(entity);
		
		void IEntityManager.DestroyEntity(Entity entity) => DestroyEntity(entity);

		T[] IEntityManager.GetEntities<T>() => GetEntities<T>();

		#endregion

		private void AddEntity(Entity entity) => _Entities.Add(entity);

		private void DestroyEntity(Entity entity) => _Entities.Remove(entity);

		public T[] GetEntities<T>() where T : Entity => _Entities.OfType<T>().ToArray();

		internal override void Update(GameTime gameTime)
			{
			if (Game.Input.GetButton(Keys.P).State == Input.ButtonState.Pressing)
				_Paused = !_Paused;

			if (_Paused)
				return;

			if(!_Reader.Advance(out var command))
				{
				Finish();
				return;
				}

			if(command is MoveLevelInstruction moveInstruction)
				Movement = moveInstruction.Direction;

			else if (command is WriteLevelInstruction writeInstruction)
				{
				_Text = writeInstruction;
				_TextTtl = writeInstruction.Duration;
				}

			else if (command is NewTargetLevelInstruction newTargetInstruction)
				{
				var Target = new TargetEntity(this, newTargetInstruction);
				AddEntity(Target);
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

			foreach (var entity in _Entities.ToArray())
				entity.Update();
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

			foreach (var entity in _Entities)
				entity.Draw(graphicsDevice, spriteBatch);

			if (_Text != null)
				Print3dCenter(spriteBatch, Game.GameFont, _Text.Text, ColorHelper.GetCgaColor(_Text.Color));

			if (_Paused)
				{
				spriteBatch.Draw(Game.Pixel, new Rectangle(0, 0, ViewSize.X, ViewSize.Y), Color.Black * 0.5f);
				Print3dCenter(spriteBatch, Game.GameFont, "P A U S E D", ColorHelper.GetCgaColor(15));
				}
			}

		private void Print3dCenter(SpriteBatch spriteBatch, SpriteFont font, String text, Color color)
			{
			var TextSize = font.MeasureString(text);
			Print3d(spriteBatch, font, text, 160 - (Int32)(TextSize.X / 2), 100 - (Int32)(TextSize.Y / 2), color);
			}

		private void Print3d(SpriteBatch spriteBatch, SpriteFont font, String text, Int32 x, Int32 y, Color color)
			{
			spriteBatch.DrawString(font, text, new Vector2(x - 1, y - 1), Color.Black);
			spriteBatch.DrawString(font, text, new Vector2(x - 1, y + 1), Color.Black);
			spriteBatch.DrawString(font, text, new Vector2(x + 1, y - 1), Color.Black);
			spriteBatch.DrawString(font, text, new Vector2(x + 1, y + 1), Color.Black);
			spriteBatch.DrawString(font, text, new Vector2(x, y), color);
			}
		}
	}