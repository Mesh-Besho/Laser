using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MeshBesho.MonoQB.Graphics;
using MeshBesho.MonoQB.Entities;
using MeshBesho.MonoQB.Storage.Save;
using Laser.Levels;

namespace Laser.Entities
	{
	internal abstract class LevelEntity : Entity
		{
		protected Sprite Sprite { get; set; }

		public LevelCodeBlock Level => Manager as LevelCodeBlock;
		public Vector2 Position { get; set; }

		protected LevelEntity(LevelCodeBlock level)
			: base(level)
			{
			}

		protected LevelEntity(SaveFileSection data, IEntityLoadContext loadContext)
			: base(loadContext.Get<LevelCodeBlock>())
			{
			Position = data.GetVector2("P");
			}

		protected override void SaveState(SaveFileSection data)
			{
			base.SaveState(data);
			data.SetVector2("P", Position);
			}

		protected override void Update(GameTime gameTime)
			{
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
				{
				OnLeavingScreen();
				Finish();
				}

			base.Update(gameTime);
			}

		protected virtual void OnLeavingScreen()
			{
			}

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			if (Sprite != null)
				spriteBatch.Draw(Sprite, FrameCount % Sprite.FrameCount, Position, GetDrawTint());
			}

		protected virtual Color GetDrawTint() => Color.White;
		}
	}
