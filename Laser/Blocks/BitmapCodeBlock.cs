using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal class BitmapCodeBlock : CodeBlock
		{
		private Double _ElapsedSeconds = 0;
		private Boolean _Blocked;
		private Boolean _AllowBlock;

		/// <summary>
		/// Allow use to skip by pressing any key.
		/// </summary>
		public Boolean AllowSkip { get; set; } = true;

		/// <summary>
		/// Duration of fade in transition.
		/// </summary>
		public TimeSpan FadeInTime { get; set; }

		/// <summary>
		/// Duration to hold after fading in, or null to wait indefinitely for user input before proceeding.
		/// </summary>
		public TimeSpan? HoldTime { get; set; }

		/// <summary>
		/// Duration of fade out transition.
		/// </summary>
		public TimeSpan FadeOutTime { get; set; }

		/// <summary>
		/// Total display time including fade in and out transitions.
		/// </summary>
		public TimeSpan TotalTime => FadeInTime + (HoldTime ?? TimeSpan.Zero) + FadeOutTime;

		/// <summary>
		/// The image to display.
		/// </summary>
		public Texture2D Foreground { get; set; }

		private BitmapCodeBlock(LaserGame game)
			: base(game)
			{
			FadeInTime = TimeSpan.FromSeconds(1);
			HoldTime = TimeSpan.FromSeconds(3);
			FadeOutTime = TimeSpan.FromSeconds(1);
			}

		public BitmapCodeBlock(LaserGame game, String bitmapName)
			: this(game)
			{
			_AllowBlock = true;
			Foreground = game.Content.Load<Texture2D>(bitmapName);
			}

		internal override void Update(GameTime gameTime)
			{
			if (_ElapsedSeconds >= FadeInTime.TotalSeconds && !HoldTime.HasValue && _AllowBlock)
				{
				_Blocked = true;
				_AllowBlock = false;
				}

			if (Game.Input.IsPressingProverbialAnyKey && AllowSkip && (_AllowBlock || _Blocked))
				{
				var HowMuchFadedIn = Math.Min(_ElapsedSeconds / FadeInTime.TotalSeconds, 1f);
				_ElapsedSeconds = TotalTime.TotalSeconds - (FadeOutTime.TotalSeconds * HowMuchFadedIn);
				_AllowBlock = false;
				_Blocked = false;
				}

			else if (!_Blocked)
				_ElapsedSeconds += gameTime.ElapsedGameTime.TotalSeconds;

			if (_ElapsedSeconds > TotalTime.TotalSeconds)
				Finish();
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
			{
			var HoldStartTime = FadeInTime.TotalSeconds;
			var HoldEndTime = HoldStartTime + (HoldTime?.TotalSeconds ?? 0);
			var EndTime = HoldEndTime + FadeOutTime.TotalSeconds;

			Single Brightness;

			if (_ElapsedSeconds < HoldStartTime)
				Brightness = (Single)(_ElapsedSeconds / FadeInTime.TotalSeconds);

			else if (_ElapsedSeconds < HoldEndTime || _Blocked)
				Brightness = 1;

			else if (_ElapsedSeconds < EndTime)
				Brightness = 1f - (Single)((_ElapsedSeconds - HoldEndTime) / FadeInTime.TotalSeconds);

			else
				Brightness = 0;

			var BrightMix = new Color(Brightness, Brightness, Brightness);

			graphicsDevice.Clear(Color.Black);
			Draw(graphicsDevice, spriteBatch, gameTime, BrightMix);
			}

		protected virtual void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime, Color blend)
			{
			spriteBatch.Draw(Foreground, graphicsDevice.Viewport.Bounds, blend);
			}
		}
	}
