using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal class StarfieldBitmapCodeBlock : CodeBlock
		{
		private Double _ElapsedSeconds = 0;
		private Boolean _Blocked;
		private Boolean _AllowBlock;

		public Boolean WaitForInput { get; set; }
		public Texture2D Foreground { get; set; }
		public TimeSpan FadeInTime { get; set; }
		public TimeSpan HoldTime { get; set; }
		public TimeSpan FadeOutTime { get; set; }

		private Vector2[] _LightStars;
		private Vector2[] _DarkStars;

		private StarfieldBitmapCodeBlock(LaserGame game)
			: base(game)
			{
			FadeInTime = TimeSpan.FromSeconds(1);
			HoldTime = TimeSpan.FromSeconds(3);
			FadeOutTime = TimeSpan.FromSeconds(1);
			}

		public StarfieldBitmapCodeBlock(LaserGame game, String bitmapName)
			: this(game)
			{
			_AllowBlock = true;
			Foreground = game.Content.Load<Texture2D>(bitmapName);

			_LightStars = new Vector2[100];
			_DarkStars = new Vector2[_LightStars.Length];

			var Rnd = new Random();

			for (var starIndex = 0; starIndex < _LightStars.Length; starIndex++)
				{
				_LightStars[starIndex] = new Vector2(Rnd.Next(320), Rnd.Next(200));
				_DarkStars[starIndex] = new Vector2(Rnd.Next(320), Rnd.Next(200));
				}
			}

		internal override void Update(GameTime gameTime)
			{
			if (_ElapsedSeconds >= FadeInTime.TotalSeconds && WaitForInput && _AllowBlock)
				{
				_Blocked = true;
				_AllowBlock = false;
				}

			if (!_Blocked)
				_ElapsedSeconds += gameTime.ElapsedGameTime.TotalSeconds;

			else if (WaitForInput && IsInputPressed())
				{
				_AllowBlock = false;
				_ElapsedSeconds = FadeInTime.TotalSeconds + HoldTime.TotalSeconds;
				_Blocked = false;
				}

			if (_ElapsedSeconds > FadeInTime.TotalSeconds + HoldTime.TotalSeconds + FadeOutTime.TotalSeconds)
				{
				Finish();
				return;
				}

			UpdateStars(_LightStars, 2);
			UpdateStars(_DarkStars, 1);
			}

		private Boolean IsInputPressed()
			{
			return Game.MouseInfo.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed;
			}

		private void UpdateStars(Vector2[] stars, Int32 movement)
			{
			for (var starIndex = 0; starIndex < stars.Length; starIndex++)
				{
				var X = stars[starIndex].X;

				if ((X-=movement) < 0)
					X = 320 - 1;

				stars[starIndex] = new Vector2(X, stars[starIndex].Y);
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

			for (var starIndex = 0; starIndex < _DarkStars.Length; starIndex++)
				spriteBatch.Draw(Game.Pixel, _DarkStars[starIndex], BrightMix * 0.5f);

			for (var starIndex = 0; starIndex < _LightStars.Length; starIndex++)
				spriteBatch.Draw(Game.Pixel, _LightStars[starIndex], BrightMix);

			spriteBatch.Draw(Foreground, graphicsDevice.Viewport.Bounds, BrightMix);
			}
		}
	}
