using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser.Entities
	{
	internal class ExplosionEntity : LevelEntity
		{
		public ExplosionEntity(LevelBlock level, Vector2 position)
			: base(level)
			{
			Position = position;
			}

		internal override void Update()
			{
			base.Update();

			if (FrameCount > 20)
				Finish();
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			spriteBatch.DrawString(Level.Game.GameFont, "BANG!", Position, Color.OrangeRed);
			}
		}
	}