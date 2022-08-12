using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laser
	{
	internal abstract class CodeBlock
		{
		public Boolean IsFinished { get; private set; }

		protected void Finish()
			{
			IsFinished = true;
			}

		internal abstract void Update(GameTime gameTime);
		internal abstract void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime);
		}

	internal class BlackPauseCodeBlack : CodeBlock
		{
		private Double _ElapsedSeconds = 0;

		public TimeSpan Time { get; set; }

		public BlackPauseCodeBlack(TimeSpan time)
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

	internal class LogoCodeBlock : StarfieldBitmapBlock
		{
		public LogoCodeBlock(ContentManager content)
			: base(content, "Extracted02")
			{
			}
		}

	internal class StarfieldBitmapBlock : CodeBlock
		{
		private Double _ElapsedSeconds = 0;
		private Texture2D _Pixel;

		public Texture2D Foreground { get; set; }
		public TimeSpan FadeInTime { get; set; }
		public TimeSpan HoldTime { get; set; }
		public TimeSpan FadeOutTime { get; set; }

		private Vector2[] _Stars;

		private StarfieldBitmapBlock()
			{
			FadeInTime = TimeSpan.FromSeconds(1);
			HoldTime = TimeSpan.FromSeconds(3);
			FadeOutTime = TimeSpan.FromSeconds(1);
			}

		public StarfieldBitmapBlock(ContentManager content, String bitmapName)
			: this()
			{
			Foreground = content.Load<Texture2D>(bitmapName);

			_Pixel = new Texture2D(Foreground.GraphicsDevice, 1, 1);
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
