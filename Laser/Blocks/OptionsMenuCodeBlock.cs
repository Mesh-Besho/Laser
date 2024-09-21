using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MeshBesho.MonoQB.Blocks;
using Laser.Entities;
using Laser.Helpers;

using MouseButtons = MeshBesho.MonoQB.Input.MouseButtons;

namespace Laser
	{
	internal class OptionsMenuCodeBlock : EntitiesCodeBlock
		{
		public new LaserGame Game => (LaserGame)base.Game;

		private readonly Texture2D _BackgroundClassic;
		private readonly Texture2D _BackgroundModern;
		private readonly TextEntity _BackItem;

		public GameOptions Options => Game.Options;

		internal OptionsMenuCodeBlock(LaserGame game)
			: base(game)
			{
			_BackgroundClassic = game.Content.Load<Texture2D>("Graphics/Title_Classic");
			_BackgroundModern = game.Content.Load<Texture2D>("Graphics/Title_Modern");

			var DifficultyItem = new OptionsMenuItemEntity<DifficultyLevel>(
				this,
				Game.GameFont,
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
				Game.GameFont,
				"Mouse Display",
				new Vector2(24, 120),
				new Vector2(240, 120),
				o => o.MouseStyle,
				(o, v) => o.MouseStyle= v,
				new[] { MouseStyles.Both, MouseStyles.Cursor, MouseStyles.Crosshair },
				textProvider: v => v == MouseStyles.Crosshair ? (Game.Options.IsStrictClassicMode ? "Crosshares" : "Crosshairs") : v.ToString()
				);

			var ModeItem = new OptionsMenuItemEntity<Boolean>(
				this,
				Game.GameFont,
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

		private void SaveAndFinish()
			{
			Save();
			Finish();
			}

		private void Save()
			{
			Game.Options.Save();
			}

		private Boolean HitTestBack()
			{
			if (Game.Input.GetButton(MouseButtons.Primary).IsPressing && _BackItem.Bounds.Contains(Game.MousePosition))
				return true;

			if (Game.Input.GetButton(MouseButtons.Secondary).IsPressing)
				return true;

			return false;
			}

		protected override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			if (HitTestBack())
				SaveAndFinish();
			}

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
			{
			var BackgroundImage = Game.Options.IsStrictClassicMode
				? _BackgroundClassic
				: _BackgroundModern;

			spriteBatch.Draw(BackgroundImage, graphicsDevice.Viewport.Bounds, Color.White);

			base.Draw(graphicsDevice, spriteBatch, gameTime);
			}

		internal void OnOptionChanged()
			{
			foreach (var entity in GetEntities<OptionsMenuItemEntity>())
				entity.Compute();
			}
		}
	}