extern alias VorbisPizza;

using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Input;

namespace Laser
	{
	public class MusicPlayer
		{
		public MusicManager Manager { get; }
		public MusicSong Song { get; }
		public MusicSection CurrentSection => Song.Schedule[_PartIndex].Section;

		private readonly DynamicSoundEffectInstance _Instance;

		private Int32 _PartIndex;
		private Int32 _LoopIndex;
		private Double _FilePosition;

		private Single _FadeValue;
		private Single _FadeTarget;
		private Single _FadeScale;
		private Single _Volume = 1f;

		internal MusicPlayer(MusicManager manager, MusicSong song)
			{
			Manager = manager;
			Song = song;
			_Instance = new DynamicSoundEffectInstance(41000, AudioChannels.Stereo);
			}

		private void SubmitBuffer(Double duration = 0.1d)
			{
			if (duration <= 0f)
				return;

			var Remaining = CurrentSection.End - _FilePosition;
			var Seconds = Math.Min(duration, Remaining);

			if (Seconds > 0f)
				{
				var Samples = CurrentSection.File.Read(ref Seconds, out var byteCount);

				if (byteCount > 0)
					{
					_Instance.SubmitBuffer(Samples, 0, byteCount);
					_FilePosition += Seconds;
					}

				else
					_FilePosition = CurrentSection.End;
				}

			if (_FilePosition >= CurrentSection.End)
				{
				AdvanceSection();
				_FilePosition = CurrentSection.File.Seek(CurrentSection.Start);
				SubmitBuffer(duration - Seconds);
				}
			}

		public Single Volume
			{
			get => _Volume;
			set
				{
				_Volume = Math.Clamp(value, 0f, 1f);
				SetVolume();
				}
			}

		private void SetVolume()
			{
			_Instance.Volume = _Volume * _FadeValue;
			}

		public Single Pan
			{
			get => _Instance.Pan;
			set => _Instance.Pan = value;
			}

		private MusicSection AdvanceSection()
			{
			var Part = Song.Schedule[_PartIndex];

			// Infinite loop
			if (Part.Loop == 0)
				return Part.Section;

			_LoopIndex++;

			if (_LoopIndex >= Part.Loop)
				{
				_LoopIndex = 0;
				_PartIndex++;

				if (_PartIndex >= Song.Schedule.Count)
					{
					// End of song. Loop?
					_PartIndex = 0;
					}
				}

			return CurrentSection;
			}

		/// <summary>
		/// Start playing.
		/// </summary>
		/// <param name="fadeInDuration">Milliseconds to fade in, or zero to start immediately.</param>
		public void Play(Int32 fadeInDuration = 0)
			{
			_FilePosition = CurrentSection.File.Seek(CurrentSection.Start, true);
			SubmitBuffer();

			if (fadeInDuration > 0)
				FadeIn(fadeInDuration);

			_Instance.Play();
			}

		public void Stop()
			{
			_Instance.Stop(true);
			}

		public void FadeIn(Int32 fadeDuration)
			{
			if (fadeDuration > 0)
				{
				// Preserve value if already in fade
				_FadeValue = (_FadeValue == _FadeTarget) ? 0f : _FadeValue;
				_FadeTarget = 1f;
				_FadeScale = 1f / fadeDuration;
				SetVolume();
				}

			else
				_FadeScale = _FadeTarget = _FadeValue = 1f;
			}

		public void FadeOut(Int32 fadeDuration)
			{
			if (fadeDuration > 0)
				{
				// Preserve value if already in fade
				_FadeValue = (_FadeValue == _FadeTarget) ? 1f : _FadeValue;
				_FadeTarget = 0f;
				_FadeScale = -1f / fadeDuration;
				SetVolume();
				}

			else
				_FadeScale = _FadeTarget = _FadeValue = 1f;
			}

		internal void Update(GameTime gameTime)
			{
			if (_Instance.PendingBufferCount <= 1)
				SubmitBuffer(0.05f);

			// TODO: Non-linear fade?

			if (_FadeValue < _FadeTarget)
				{
				_FadeValue = Math.Clamp(_FadeValue + _FadeScale * (Single)gameTime.ElapsedGameTime.TotalMilliseconds, 0f, _FadeTarget);
				SetVolume();
				}

			else if (_FadeValue > _FadeTarget)
				{ 
				_FadeValue = Math.Clamp(_FadeValue + _FadeScale * (Single)gameTime.ElapsedGameTime.TotalMilliseconds, _FadeTarget, 1f);
				SetVolume();
				}

			if (Keyboard.GetState().IsKeyDown(Keys.D1))
				FadeIn(1000);

#if DEBUG
			if (Manager.Game.Input.GetButton(Microsoft.Xna.Framework.Input.Keys.OemCloseBrackets).IsPressing)
				_FilePosition = CurrentSection.File.Seek(Math.Clamp(CurrentSection.End - 5, CurrentSection.Start, CurrentSection.End));
#endif
			}
		}
	}
