using System;
using System.Runtime.CompilerServices;
using Laser.Helpers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser.Entities
	{
	internal class HudEntity : Entity
		{
		private readonly LevelBlock _Level;
		
		private String _ScoreText;
		private Int32 _ScoreWidth;

		public HudEntity(LevelBlock level)
			: base(level)
			{
			_Level = level;
			DrawZ = LevelBlock.LayerText;
			}

		internal override void Update()
			{
			var Player = _Level.GetPlayer();
			var Font = _Level.Game.GameFont;

			_ScoreText = Player.Score.ToString();
			_ScoreWidth = (Int32)Font.MeasureString(_ScoreText).X;
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			var Player = _Level.GetPlayer();
			var Font = _Level.Game.GameFont;

			// Score
			spriteBatch.DrawString3D(Font, _ScoreText, 316 - _ScoreWidth, 4, Color.White);

			// Weapon
			var Weapon = Player.PrimaryWeapon.GetInfo();
			spriteBatch.DrawString3D(Font, Weapon.Name, 4, 4, Color.White);

			if (Weapon.HasAmmo)
				DrawBar(spriteBatch, 4, 14, Weapon.AmmoCurrent, Weapon.AmmoMax, 45 - (Weapon.AmmoMax / 12));

			// Shield
			var CurrentHealth = Player.Health;
			var MaxHealth = _Level.Game.Options.MaxHealth;
			DrawBar(spriteBatch, 4, 180, CurrentHealth, MaxHealth, 45 - (CurrentHealth / 120));
			spriteBatch.DrawString3D(Font, "Shields", 4, 188, Color.White);
			}

		private void DrawBar(SpriteBatch spriteBatch, int x, int y, int fill, int max, int vgaColor)
			{
			var Scale = max / 100;
			spriteBatch.DrawRectangle(new Rectangle(x, y, 2 + max / Scale, 5), Color.Black);
			spriteBatch.DrawRectangle(new Rectangle(x+1, y+1, fill / Scale, 3), ColorHelper.GetVgaColor(vgaColor));
			}
		}
	}
