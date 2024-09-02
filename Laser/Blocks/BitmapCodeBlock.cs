using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MeshBesho.MonoQB.Blocks;

namespace Laser
	{
	internal class BitmapCodeBlock : CodeBlock
		{
		protected Double ElapsedSeconds { get; private set; }
		protected Single FadeValue { get; private set; }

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

		public Boolean IsFadingIn => ElapsedSeconds < FadeInTime.TotalSeconds;

		public Boolean IsFadingOut => ElapsedSeconds >= (FadeInTime + HoldTime ?? TimeSpan.Zero).TotalSeconds;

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

		private Single CalculateFadeValue()
			{
			var HoldStartTime = FadeInTime.TotalSeconds;
			var HoldEndTime = HoldStartTime + (HoldTime?.TotalSeconds ?? 0);
			var EndTime = HoldEndTime + FadeOutTime.TotalSeconds;

			if (ElapsedSeconds < HoldStartTime)
				return (Single)(ElapsedSeconds / FadeInTime.TotalSeconds);

			else if (ElapsedSeconds < HoldEndTime || _Blocked)
				return 1;

			else if (ElapsedSeconds < EndTime)
				return 1f - (Single)((ElapsedSeconds - HoldEndTime) / FadeInTime.TotalSeconds);

			else
				return 0;
			}

		protected override void Update(GameTime gameTime)
			{
			FadeValue = CalculateFadeValue();

			if (ElapsedSeconds >= FadeInTime.TotalSeconds && !HoldTime.HasValue && _AllowBlock)
				{
				_Blocked = true;
				_AllowBlock = false;
				}

			if (Game.Input.IsPressingProverbialAnyKey && AllowSkip && (_AllowBlock || _Blocked))
				{
				ElapsedSeconds = TotalTime.TotalSeconds - (FadeOutTime.TotalSeconds * FadeValue);
				_AllowBlock = false;
				_Blocked = false;
				}

			else if (!_Blocked)
				ElapsedSeconds += gameTime.ElapsedGameTime.TotalSeconds;

			if (ElapsedSeconds > TotalTime.TotalSeconds)
				{
				FadeValue = 0;
				Finish();
				}
			}

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
			{
			var BrightMix = new Color(FadeValue, FadeValue, FadeValue);

			graphicsDevice.Clear(Color.Black);
			Draw(graphicsDevice, spriteBatch, gameTime, BrightMix);
			}

		protected virtual void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime, Color blend)
			{
			spriteBatch.Draw(Foreground, graphicsDevice.Viewport.Bounds, blend);
			}
		}
	}
