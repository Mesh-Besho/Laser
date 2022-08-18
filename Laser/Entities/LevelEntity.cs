using Laser.Levels;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Laser.Entities
	{
	internal abstract class LevelEntity : Entity
		{
		public LevelBlock Level { get; }

		protected Sprite Sprite { get; set; }
		public Vector2 Position { get; set; }
		public Int32 FrameCount { get; private set; }

		protected LevelEntity(LevelBlock level)
			: base(level)
			{
			Level = level;
			FrameCount = -1;
			}

		internal override void Update()
			{
			FrameCount++;

			if (Level.Movement == MovementDirection.Up)
				Position += Vector2.UnitY;

			else if (Level.Movement == MovementDirection.Down)
				Position -= Vector2.UnitY;

			else if (Level.Movement == MovementDirection.Left)
				Position += Vector2.UnitX;

			else if (Level.Movement == MovementDirection.Right)
				Position -= Vector2.UnitX;

			var MarginLeft = 8 + (Sprite?.Size.X ?? 0) - (Sprite?.Origin.X ?? 0);
			var MarginRight = 8 + (Sprite?.Origin.X ?? 0);
			var MarginTop = 8 + (Sprite?.Size.Y ?? 0) - (Sprite?.Origin.Y ?? 0);
			var MarginBottom = 8 + (Sprite?.Origin.Y ?? 0);

			var ValidBounds = new Rectangle(0 - (Int32)MarginLeft, 0 - (Int32)MarginTop, 320 - 1 + (Int32)MarginLeft + (Int32)MarginRight, 200 - 1 + (Int32)MarginTop + (Int32)MarginBottom);

			if (!ValidBounds.Contains(Position))
				Manager.DestroyEntity(this);
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			if (Sprite != null)
				spriteBatch.Draw(Sprite, Position, Color.White);
			}
		}
	}
