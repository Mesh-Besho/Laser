using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Laser.Helpers;

namespace Laser
	{
	internal class OptionsMenuCodeBlock : EntitiesCodeBlock
		{
		private readonly Texture2D _Background;
		private readonly TextEntity _BackItem;

		internal OptionsMenuCodeBlock(LaserGame game)
			: base(game)
			{
			_Background = game.Content.Load<Texture2D>("Extracted00");

			var DifficultyItem = new OptionsMenuItemEntity<DifficultyLevel>(
				this,
				"Difficulty",
				new Vector2(24, 100),
				new Vector2(240, 100),
				o => o.Difficulty,
				(o, v) => o.Difficulty = v,
				new[] { DifficultyLevel.Easy, DifficultyLevel.Medium, DifficultyLevel.Hard },
				colorProvider: v => v switch
					{
					DifficultyLevel.Easy => ColorHelper.GetVgaColor(10),
					DifficultyLevel.Medium => ColorHelper.GetVgaColor(9),
					DifficultyLevel.Hard => ColorHelper.GetVgaColor(12),
					_ => Color.White
					}
				);

			var MouseItem = new OptionsMenuItemEntity<MouseStyles>(
				this,
				"Mouse Display",
				new Vector2(24, 120),
				new Vector2(240, 120),
				o => o.MouseStyle,
				(o, v) => o.MouseStyle= v,
				new[] { MouseStyles.Both, MouseStyles.Cursor, MouseStyles.Crosshair },
				textProvider: v => v == MouseStyles.Crosshair ? "Crosshares" : v.ToString()
				);

			var ModeItem = new OptionsMenuItemEntity<Boolean>(
				this,
				"True Classic Mode (Bugs)",
				new Vector2(24, 140),
				new Vector2(240, 140),
				o => o.IsStrictClassicMode,
				(o, v) => o.IsStrictClassicMode = v,
				new[] { false, true },
				textProvider: v => v ? "On" : "Off"
				);

			_BackItem = new TextEntity(this, "^ Back ^", 130, 180, Game.GameFont, Color.White);

			AddEntity(DifficultyItem);
			AddEntity(MouseItem);
			AddEntity(ModeItem);
			AddEntity(_BackItem);
			}

		public override Boolean ShowMouse => true;

		private Boolean HitTestBack()
			{
			if (Game.Input.GetButton(Input.MouseButtons.Primary).State == Input.ButtonState.Pressing && _BackItem.Bounds.Contains(Game.MousePosition))
				return true;

			if (Game.Input.GetButton(Input.MouseButtons.Secondary).State == Input.ButtonState.Pressing)
				return true;

			return false;
			}

		internal override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			if (HitTestBack())
				SaveAndFinish();
			}

		private void SaveAndFinish()
			{
			Save();
			Finish();
			}

		private void Save()
			{
			Game.Options.Save();
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
			{
			spriteBatch.Draw(_Background, graphicsDevice.Viewport.Bounds, Color.White);

			base.Draw(graphicsDevice, spriteBatch, gameTime);
			}
		}
	}