using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal class StarfieldBitmapBlock : CodeBlock
		{
		private Double _ElapsedSeconds = 0;
		private Texture2D _Pixel;

		public Texture2D Foreground { get; set; }
		public TimeSpan FadeInTime { get; set; }
		public TimeSpan HoldTime { get; set; }
		public TimeSpan FadeOutTime { get; set; }

		private Vector2[] _Stars;

		private StarfieldBitmapBlock(LaserGame game)
			: base(game)
			{
			FadeInTime = TimeSpan.FromSeconds(1);
			HoldTime = TimeSpan.FromSeconds(3);
			FadeOutTime = TimeSpan.FromSeconds(1);
			}

		public StarfieldBitmapBlock(LaserGame game, String bitmapName)
			: this(game)
			{
			Foreground = game.Content.Load<Texture2D>(bitmapName);

			_Pixel = new Texture2D(game.GraphicsDevice, 1, 1);
			_Pixel.SetData(new[] { Color.White });

			_Stars = new Vector2[320];

			var Rnd = new Random();

			for(var starIndex = 0; starIndex<_Stars.Length;starIndex++)
				_Stars[starIndex] = new Vector2(Rnd.Next(320), Rnd.Next(200));
			}

		internal override void Update(GameTime gameTime)
			{
			_ElapsedSeconds += gameTime.ElapsedGameTime.TotalSeconds;

			if (_ElapsedSeconds > FadeInTime.TotalSeconds + HoldTime.TotalSeconds + FadeOutTime.TotalSeconds)
				{
				Finish();
				return;
				}

			for (var starIndex = 0; starIndex < _Stars.Length; starIndex++)
				{
				var X = _Stars[starIndex].X;

				if ((X--) < 0)
					X = 320 - 1;

				_Stars[starIndex] = new Vector2(X, _Stars[starIndex].Y);
				}
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
			{
			var HoldStartTime = FadeInTime.TotalSeconds;
			var HoldEndTime = HoldStartTime + HoldTime.TotalSeconds;
			var EndTime = HoldEndTime + FadeOutTime.TotalSeconds;

			Single Brightness;

			if (_ElapsedSeconds < HoldStartTime)
				Brightness = (Single)(_ElapsedSeconds / FadeInTime.TotalSeconds);

			else if (_ElapsedSeconds < HoldEndTime)
				Brightness = 1;

			else if (_ElapsedSeconds < EndTime)
				Brightness = 1f - (Single)((_ElapsedSeconds - HoldEndTime) / FadeInTime.TotalSeconds);

			else
				Brightness = 0;

			var BrightMix = new Color(Brightness, Brightness, Brightness);

			graphicsDevice.Clear(Color.Black);

			for (var starIndex = 0; starIndex < _Stars.Length; starIndex++)
				spriteBatch.Draw(_Pixel, _Stars[starIndex], BrightMix);

			spriteBatch.Draw(Foreground, graphicsDevice.Viewport.Bounds, BrightMix);
			}
		}
	}
