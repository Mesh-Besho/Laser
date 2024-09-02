using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MeshBesho.MonoQB.Entities;
using MeshBesho.MonoQB.Graphics;

namespace Laser.Entities
	{
	internal class BouncingFuzzEntity : Entity
		{
		private Color[] _Palette;

		private const System.Int32 _Speed = 5;
		private System.Int32 _SpotX = 0;
		private System.Int32 _SpotY = 0;
		private System.Int32 _MoveX = _Speed;
		private System.Int32 _MoveY = _Speed;

		public BouncingFuzzEntity(IEntityManager manager)
			: base(manager)
			{
			_Palette = Enumerable.Range(4, 8)
				.Select(v => new Color(0, 0, v * 8))
				.ToArray();
			}

		protected override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			_SpotX += _MoveX;
			_SpotY += _MoveY;

			if (_SpotX <= 0)
				_MoveX = _Speed;

			else if (_SpotX >= 319)
				_MoveX = -_Speed;

			if (_SpotY <= 0)
				_MoveY = _Speed;

			else if (_SpotY >= 199)
				_MoveY = -_Speed;
			}

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			base.Draw(graphicsDevice, spriteBatch);

			for (var x = 0; x < 319; x++)
				{
				spriteBatch.DrawLine(Manager.Game.Pen, new Vector2(x, 0), new Vector2(_SpotX, _SpotY), _Palette[LaserGame.Chaos.Next(_Palette.Length)]);
				spriteBatch.DrawLine(Manager.Game.Pen, new Vector2(x, 199), new Vector2(_SpotX, _SpotY), _Palette[LaserGame.Chaos.Next(_Palette.Length)]);
				}

			for (var y = 0; y < 199; y++)
				{
				spriteBatch.DrawLine(Manager.Game.Pen, new Vector2(0, y), new Vector2(_SpotX, _SpotY), _Palette[LaserGame.Chaos.Next(_Palette.Length)]);
				spriteBatch.DrawLine(Manager.Game.Pen, new Vector2(319, y), new Vector2(_SpotX, _SpotY), _Palette[LaserGame.Chaos.Next(_Palette.Length)]);
				}
			}
		}
	}
