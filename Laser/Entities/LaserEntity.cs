using System;
using System.Linq;
using Laser.Helpers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser.Entities
	{
	internal class LaserEntity : TargetBaseEntity
		{
		public LaserType Type { get; set; }
		public Int32 ChargeMax { get; set; }
		public Int32 Charge { get; set; }
		public Int32 Damage { get; set; }

		private readonly Sprite _CoreSprite;
		private readonly Sprite[] _BeamSprites;
		private readonly Color _BeamColor;

		public LaserEntity(LevelCodeBlock level, NewLaserLevelInstruction instruction)
			: base(level, GetTextureName(instruction.Type))
			{
			DrawZ = LevelCodeBlock.LayerTargets;
			Type = instruction.Type;
			Score = 5000;

			if (Type == LaserType.Red)
				{
				HitPoints = 3;
				ChargeMax = 64;
				Damage = 100;
				_BeamSprites = GetBeamSprites("Slow", 3);
				_BeamColor = ColorHelper.GetCgaColor(4);
				}

			else if (Type == LaserType.Blue)
				{
				HitPoints = 5;
				ChargeMax = 64;
				Damage = 300;
				_BeamSprites = GetBeamSprites("Slow", 3);
				_BeamColor = ColorHelper.GetCgaColor(1);
				}

			else if (Type == LaserType.Green)
				{
				HitPoints = 20;
				ChargeMax = 20;
				Damage = 30;
				_BeamSprites = GetBeamSprites("Fast", 10);
				_BeamColor = ColorHelper.GetCgaColor(2);
				}

			Sprite.SetOriginCenter();
			_CoreSprite = new Sprite(Manager.Content.Load<Texture2D>("LaserCore"));
			_CoreSprite.SetOriginCenter();
			

			Position = level.GetStartPosition(instruction.Offset, Sprite);
			}

		private static String GetTextureName(LaserType type)
			{
			if (type == LaserType.Red)
				return "LaserFrameRed";

			if (type == LaserType.Blue)
				return "LaserFrameBlue";
			
			if(type == LaserType.Green)
				return "LaserFrameGreen";
			
			throw new ArgumentOutOfRangeException();
			}

		private Sprite[] GetBeamSprites(String suffix, Int32 count)
			{
			return Enumerable.Range(1, count)
				.Select(i => 
					{
					var BeamSprite = new Sprite(Manager.Content.Load<Texture2D>($"LaserBeam{suffix}{i}"));
					BeamSprite.SetOriginCenter();
					return BeamSprite;
					})
				.ToArray();
			}

		internal override void Update(GameTime gameTime)
			{
			Charge++;

			if(Charge >= ChargeMax)
				{
				Charge = 0;

				foreach (var player in Level.Session.Players)
					player.AdjustHealthTarget(-Damage);
				}

			base.Update(gameTime);
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			base.Draw(graphicsDevice, spriteBatch);

			// Core
			var A = GetColorArray();
			spriteBatch.Draw(_CoreSprite, 0, Position, A[Charge]);

			// Beam
			// Bug in original means final frame is never used
			if (Charge > ChargeMax - _BeamSprites.Length)
				{
				var Frame = 0 - (ChargeMax - (Charge + _BeamSprites.Length)) - 1;
				spriteBatch.Draw(_BeamSprites[Frame], 0, Position, _BeamColor);
				}
			}

		internal override void OnHit(WeaponEntity weapon, Vector2 hitLocation)
			{
			// If hit by a weapon that does more than single damage (rocket), and the laser has more than 1 hit point, 
			// and the damage would have destroyed the laser, it has a 50% chance to survive with 1 hit point instead.
			// Classic does not care about the current hit points.

			if (weapon.Damage > 1 && (HitPoints > 1 || Level.IsClassic) && (HitPoints - weapon.Damage) <= 0 && LaserGame.Chaos.NextBoolean())
				HitPoints = 1;

			else
				base.OnHit(weapon, hitLocation);
			}

		private Color[] GetColorArray()
			{
			if (Type == LaserType.Red)
				return ColorHelper.LaserChargeColorsRed;

			if (Type == LaserType.Blue)
				return ColorHelper.LaserChargeColorsBlue;

			return ColorHelper.LaserChargeColorsGreen;
			}
		}
	}
