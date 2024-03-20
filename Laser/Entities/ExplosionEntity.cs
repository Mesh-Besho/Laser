using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace Laser.Entities
	{
	internal class ExplosionEntity : LevelEntity
		{
		public ExplosionEntity(LevelCodeBlock level, Vector2 position)
			: base(level)
			{
			Position = position;

			var Tex = Manager.Content.Load<Texture2D>("Extracted04");
			Sprite = new Sprite(Tex, Vector2.Zero, Vector2.Zero, new Vector2(32, 45), 7);
			Sprite.SetOriginCenter();

			var Sound = Manager.Content.Load<SoundEffect>("Sounds\\Explosion");
			Manager.AddEntity(new SoundEntity(Manager, Sound, false, exclusivity: new SoundEntity.ChannelExclusivity("Explosion", 0) { StopOtherImmediately = true }));
			}

		internal override void Update(GameTime gameTime)
			{
			if (FrameCount >= Sprite.FrameCount - 1)
				{
				Finish();
				return;
				}

			base.Update(gameTime);
			}
		}
	}