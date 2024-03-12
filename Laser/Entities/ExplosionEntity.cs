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

			var Tex = Manager.Content.Load<Texture2D>("Extracted04");
			Sprite = new Sprite(Tex, Vector2.Zero, Vector2.Zero, new Vector2(32, 45), 7);
			Sprite.SetOriginCenter();
			}

		internal override void Update()
			{
			if (FrameCount >= Sprite.FrameCount - 1)
				{
				Finish();
				return;
				}

			base.Update();
			}
		}
	}