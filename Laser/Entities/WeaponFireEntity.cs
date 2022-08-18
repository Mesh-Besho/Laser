using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser.Entities
	{
	internal class WeaponFireEntity : Entity
		{
		private static Int32 _EverDrawn;
		private readonly LevelBlock _Level;
		private readonly Color _Color;
		private Int32 _FrameCount;

		public WeaponFireEntity(LevelBlock level, Color color)
			: base(level)
			{
			_Level = level;
			_Color = color;
			_FrameCount = -1;
			}

		internal override void Update()
			{
			_FrameCount++;

			if (_FrameCount >= 1)
				{
				_FrameCount = -1;
				Manager.DestroyEntity(this);
				}
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			if (_FrameCount < 0)
				return;

			_EverDrawn++;

			var Position = _Level.Game.MousePosition;

			spriteBatch.DrawLine(new Vector2(0, 0), new Vector2(Position.X, Position.Y), _Color);
			spriteBatch.DrawLine(new Vector2(320 - 1, 0), new Vector2(Position.X, Position.Y), _Color);
			spriteBatch.DrawLine(new Vector2(0, 200 - 1), new Vector2(Position.X, Position.Y), _Color);
			spriteBatch.DrawLine(new Vector2(320 - 1, 200 - 1), new Vector2(Position.X, Position.Y), _Color);
			}
		}
	}
