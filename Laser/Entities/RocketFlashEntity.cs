using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MeshBesho.MonoQB.Entities;
using MeshBesho.MonoQB.Graphics;
using Laser.Helpers;

namespace Laser.Entities
	{
	internal class RocketFlashEntity : Entity
		{
		public RocketFlashEntity(LevelCodeBlock level)
			: base(level)
			{
			}

		protected override void Update(GameTime gameTime)
			{
			if (FrameCount == 5)
				Manager.DestroyEntity(this);

			base.Update(gameTime);
			}

		public override Int32 DrawZ => LevelCodeBlock.LayerPauseOverlay;

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			if (FrameCount % 2 != 0)
				return;

			spriteBatch.FillRectangle(Manager.Game.Pen, new Rectangle(0, 0, 320, 200), ColorHelper.GetVgaColor(27));
			}
		}
	}
