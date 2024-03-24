using Laser.Entities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal class OverlayEntity : Entity
		{
		public OverlayEntity(IEntityManager manager)
			: base(manager)
			{
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			var ViewSize = graphicsDevice.Viewport.Bounds.Size;
			spriteBatch.Draw(Manager.Game.Pixel, new Rectangle(0, 0, ViewSize.X, ViewSize.Y), Color.Black * 0.70f);
			}
		}
	}
