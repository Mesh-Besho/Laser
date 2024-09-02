using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MeshBesho.MonoQB.Entities;
using MeshBesho.MonoQB.Graphics;
using Laser.Entities;

namespace Laser
	{
	internal class OverlayEntity : Entity
		{
		public LaserGame Game => (LaserGame)base.Manager.Game;

		public OverlayEntity(IEntityManager manager)
			: base(manager)
			{
			}
		
		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			var ViewSize = graphicsDevice.Viewport.Bounds.Size;
			spriteBatch.FillRectangle(Game.Pen, new Rectangle(0, 0, ViewSize.X, ViewSize.Y), Color.Black * 0.70f);
			}
		}
	}
