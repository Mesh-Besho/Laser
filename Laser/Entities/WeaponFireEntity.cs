using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MeshBesho.MonoQB.Entities;
using MeshBesho.MonoQB.Graphics;

namespace Laser.Entities
	{
	internal class WeaponFireEntity : Entity
		{
		private readonly LevelCodeBlock _Level;
		private readonly Color _Color;
		private Int32 _FrameCount;

		public WeaponFireEntity(LevelCodeBlock level, Color color)
			: base(level)
			{
			_Level = level;
			_Color = color;
			_FrameCount = -1;
			}

		protected override void Update(GameTime gameTime)
			{
			_FrameCount++;

			if (_FrameCount >= 1)
				{
				_FrameCount = -1;
				Manager.DestroyEntity(this);
				}
			}

		public override Int32 DrawZ => LevelCodeBlock.LayerWeapon;

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			if (_FrameCount < 0)
				return;

			var Position = _Level.Game.MousePosition;

			spriteBatch.DrawLine(Manager.Game.Pen, new Vector2(0, 0), new Vector2(Position.X, Position.Y), _Color);
			spriteBatch.DrawLine(Manager.Game.Pen, new Vector2(320 - 1, 0), new Vector2(Position.X, Position.Y), _Color);
			spriteBatch.DrawLine(Manager.Game.Pen, new Vector2(0, 200 - 1), new Vector2(Position.X, Position.Y), _Color);
			spriteBatch.DrawLine(Manager.Game.Pen, new Vector2(320 - 1, 200 - 1), new Vector2(Position.X, Position.Y), _Color);
			}
		}
	}
