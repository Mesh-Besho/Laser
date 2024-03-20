using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace Laser.Entities
	{
	internal class SoundEntity : Entity
		{
		private static Dictionary<String, SoundEntity> _Channels = new Dictionary<String, SoundEntity>();

		public SoundEffect Sound { get; private set; }

		private SoundEffectInstance _Instance;
		private CancellationToken? _CancellationToken;
		private ChannelExclusivity _Exclusivity;

		public SoundEntity(IEntityManager manager, SoundEffect sound, Boolean loop = false, CancellationToken? cancellationToken = null, ChannelExclusivity? exclusivity = null)
			: base(manager)
			{
			if (sound == null)
				throw new ArgumentNullException(nameof(sound));

			_Exclusivity = exclusivity ?? default;

			if (_Exclusivity.ChannelName != null)
				{
				if (_Channels.TryGetValue(_Exclusivity.ChannelName, out var existing))
					{
					// If existing user of our channel is higher priority, play nothing and finish. Otherwise kill the other existing entity.
					if (_Exclusivity.Priority < existing._Exclusivity.Priority)
						{
						Finish();
						return;
						}

					existing.Stop(_Exclusivity.StopOtherImmediately);
					}

				_Channels[_Exclusivity.ChannelName] = this;
				}

			Sound = sound;

			_CancellationToken = cancellationToken;

			_Instance = Sound.CreateInstance();
			_Instance.IsLooped = loop;
			_Instance.Volume = manager.Game.Options.SoundVolumeEffects;
			_Instance.Play();
			}

		internal override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			// If we failed a channel priority check, it's possible that instance is null for one frame
			if (_Instance == null)
				return;

			if (_CancellationToken?.IsCancellationRequested ?? false)
				{
				// Stop looping but let sound finish
				Stop(false);
				}

			if (!_Instance.IsLooped && _Instance.State == SoundState.Stopped)
				{
				Finish();
				return;
				}

			if (_Exclusivity.PriorityDegrades && _Exclusivity.Priority > 0)
				_Exclusivity.Priority--;
			}

		private void Stop(Boolean immediate)
			{
			if (immediate)
				_Instance.Stop();

			else
				{
				if (_Instance.IsLooped)
					_Instance.IsLooped = false;

				else
					// Allow to stop naturally
					;// _Instance.Stop(false);
				}
			}

		protected override void OnFinish()
			{
			_Instance?.Stop(true);

			if (_Exclusivity.ChannelName != null && _Channels.TryGetValue(_Exclusivity.ChannelName, out var existing) && ReferenceEquals(this, existing))
				_Channels.Remove(_Exclusivity.ChannelName);

			base.OnFinish();
			}

		public struct ChannelExclusivity
			{
			public String ChannelName { get; set; } = null;
			public Int32 Priority { get; set; } = 0;

			/// <summary>
			/// If new sound has higher priority, immediately stop the existing sound.
			/// Otherwise let existing sound play but block lower priority sounds from starting.
			/// </summary>
			public Boolean StopOtherImmediately { get; set; } = true;

			/// <summary>
			/// Priority decreases by one evey frame.
			/// </summary>
			public Boolean PriorityDegrades { get; set; } = false;

			public ChannelExclusivity(String name, Int32 priority)
				{
				ChannelName = name;
				Priority = priority;
				}
			}
		}
	}
