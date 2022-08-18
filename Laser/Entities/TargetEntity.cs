using Laser.Helpers;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Laser.Entities
	{
	internal class TargetEntity : LevelEntity
		{
		public Int32 Score { get; set; }
		public Int32 HitPoints { get; set; }
		public TargetType Type { get; set; }


		protected TargetEntity(LevelBlock level)
			: base(level)
			{
			}

		public TargetEntity(LevelBlock level, NewTargetLevelInstruction instruction)
			: this(level)
			{
			Type = instruction.Type;
			HitPoints = instruction.Hitpoints;

			Sprite = new Sprite(Manager.Content.Load<Texture2D>("Target"));
			Sprite.SetOriginCenter();
			Position = level.GetStartPosition(instruction.Offset, Sprite);
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			spriteBatch.Draw(Sprite, Position, ColorHelper.GetCgaColor(HitPoints + 8));
			}
		}
	}
