using System;
using MeshBesho.MonoQB.Blocks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace Laser
	{
	internal class LogoModernCodeBlock : BitmapCodeBlock
		{
		private readonly SoundEffect _Sound;
		private SoundEffectInstance _SoundInstance;

		public LogoModernCodeBlock(LaserGame game)
			: base(game, "MeshBesho")
			{
			_Sound = game.Content.Load<SoundEffect>("Sounds/MeshBesho");

			FadeInTime = TimeSpan.FromSeconds(0.5f);
			FadeOutTime = TimeSpan.FromSeconds(0.5f);
			HoldTime = TimeSpan.FromSeconds(1.5f);
			}

		public override CodeBlockMouseMode MouseMode => CodeBlockMouseMode.SystemHidden;

		protected override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			if (_SoundInstance == null)
				{
				_SoundInstance = _Sound.CreateInstance();
				_SoundInstance.Play();
				}

			else if (IsFadingOut && _SoundInstance.State == SoundState.Playing)
				_SoundInstance.Volume = FadeValue;
			}

		protected override void OnStop()
			{
			_SoundInstance?.Stop();

			base.OnStop();
			}
		}
	}
