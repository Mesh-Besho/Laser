using Microsoft.Xna.Framework.Graphics;
using Laser.Helpers;

namespace Laser.Entities
	{
	internal class TargetEntity : TargetBaseEntity
		{
		public TargetType Type { get; set; }

		protected TargetEntity(LevelCodeBlock level)
			: base(level)
			{
			DrawZ = LevelCodeBlock.LayerTargets;
			}

		public TargetEntity(LevelCodeBlock level, NewTargetLevelInstruction instruction)
			: this(level)
			{
			Type = instruction.Type;
			HitPoints = instruction.Hitpoints;
			Score = HitPoints * 100;

			Sprite = new Sprite(Manager.Content.Load<Texture2D>("Target"));
			Sprite.SetOriginCenter();
			Position = level.GetStartPosition(instruction.Offset, Sprite);
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			spriteBatch.Draw(Sprite, 0, Position, ColorHelper.GetCgaColor(HitPoints + 8));
			}
		}
	}
