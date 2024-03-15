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
			: base(level)
			{
			DrawZ = LevelCodeBlock.LayerTargets;
			Type = instruction.Type;

			if (Type == LaserType.Red)
				{
				Sprite = new Sprite(Manager.Content.Load<Texture2D>("LaserFrameRed"));
				HitPoints = 3;
				ChargeMax = 64;
				Damage = 100;
				_BeamSprites = GetBeamSprites("Slow", 3);
				_BeamColor = ColorHelper.GetCgaColor(4);
				}

			else if (Type == LaserType.Blue)
				{
				Sprite = new Sprite(Manager.Content.Load<Texture2D>("LaserFrameBlue"));
				HitPoints = 5;
				ChargeMax = 64;
				Damage = 300;
				_BeamSprites = GetBeamSprites("Slow", 3);
				_BeamColor = ColorHelper.GetCgaColor(1);
				}

			else if (Type == LaserType.Green)
				{
				Sprite = new Sprite(Manager.Content.Load<Texture2D>("LaserFrameGreen"));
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
				Level.GetPlayer().AdjustHealthTarget(-Damage);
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
