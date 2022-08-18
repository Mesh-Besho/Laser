using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal class BlackPauseCodeBlock : CodeBlock
		{
		private Double _ElapsedSeconds = 0;

		public TimeSpan Time { get; set; }

		public BlackPauseCodeBlock(LaserGame game, TimeSpan time)
			: base(game)
			{
			Time = time;
			}

		internal override void Update(GameTime gameTime)
			{
			_ElapsedSeconds += gameTime.ElapsedGameTime.TotalSeconds;

			if (_ElapsedSeconds > Time.TotalSeconds)
				Finish();
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
			{
			graphicsDevice.Clear(Color.Black);
			}
		}
	}
