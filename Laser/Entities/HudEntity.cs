using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MeshBesho.MonoQB.Entities;
using MeshBesho.MonoQB.Graphics;
using Laser.Helpers;

namespace Laser.Entities
	{
	internal class HudEntity : Entity
		{
		private readonly LevelCodeBlock _Level;

		private String _ScoreText = String.Empty;
		private Int32 _ScoreWidth = 0;

		public HudEntity(LevelCodeBlock level)
			: base(level)
			{
			_Level = level;
			}

		protected override void Update(GameTime gameTime)
			{
			var Player = _Level.Session.LocalPlayer;
			var Font = _Level.Game.GameFont;

			_ScoreText = Player.Score.ToString();
			_ScoreWidth = (Int32)Font.MeasureString(_ScoreText).X;
			}

		public override Int32 DrawZ => LevelCodeBlock.LayerText;

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			var Player = _Level.Session.LocalPlayer;
			var Font = _Level.Game.GameFont;

			// Score
			spriteBatch.DrawString3D(Font, _ScoreText, 316 - _ScoreWidth, 4, Color.White);

			// Primary Weapon
			var Weapon = Player.PrimaryWeapon?.GetInfo();
			spriteBatch.DrawString3D(Font, Weapon?.Name ?? "No Weapon", 4, 4, Color.White);

			if (Weapon != null && Weapon.Value.HasAmmo)
				DrawBar(spriteBatch, 4, 14, Weapon.Value.AmmoCurrent, Weapon.Value.AmmoMax, 1f, 45 - (Weapon.Value.AmmoMax / 12));

			// Secondary Weapon
			Weapon = Player.SecondaryWeapon?.GetInfo();
			if (Weapon != null && Weapon.Value.HasAmmo)
				DrawAmmo(spriteBatch, 4, 22, _Level.GetPlayer().SecondaryWeapon, Weapon.Value);

			// Shield
			var CurrentHealth = Player.Health;
			var MaxHealth = _Level.Game.Options.MaxHealth;
			DrawBar(spriteBatch, 4, 180, CurrentHealth, MaxHealth, 0.1f, 45 - (CurrentHealth / 120));
			spriteBatch.DrawString3D(Font, "Shields", 4, 188, Color.White);
			}

		private void DrawAmmo(SpriteBatch spriteBatch, Int32 x, Int32 y, WeaponEntity weapon, WeaponInfo info)
			{
			var Sprite = weapon.AmmoSprite;

			if (Sprite == null)
				return;

			for (var i = 0; i < info.AmmoCurrent; i++)
				{
				spriteBatch.Draw(Sprite, FrameCount % Sprite.FrameCount, new Vector2(x, y), Color.White);
				x += (Int32)Sprite.Size.X + 2;
				}
			}

		private void DrawBar(SpriteBatch spriteBatch, Int32 x, Int32 y, Int32 fill, Int32 max, Single scale, Int32 vgaColor)
			{
			spriteBatch.FillRectangle(Manager.Game.Pen, new Rectangle(x, y, 2 + (Int32)(max * scale), 5), Color.Black);
			spriteBatch.FillRectangle(Manager.Game.Pen, new Rectangle(x+1, y+1, (Int32)(fill * scale), 3), ColorHelper.GetVgaColor(vgaColor));
			}
		}
	}
