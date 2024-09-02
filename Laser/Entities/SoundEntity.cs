using System;
using System.Threading;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using MeshBesho.MonoQB.Entities;
using MeshBesho.MonoQB.Sound;

namespace Laser.Entities
	{
	public class SoundEntity : Entity
		{
		private SoundPlayer _Player;
		private CancellationToken? _CancellationToken;

		private SoundEntity(IEntityManager manager, SoundEffect sound, CancellationToken? cancellationToken = null)
		: base(manager)
			{
			ArgumentNullException.ThrowIfNull(sound);

			_CancellationToken = cancellationToken;
			}

		public SoundEntity(IEntityManager manager, SoundEffect sound, String channel, Int32? priority = 0, Boolean loop = false, CancellationToken? cancellationToken = null)
			: this(manager, sound, cancellationToken)
			{
			var Manager = manager.Game.Services.GetService<SoundManager>();
			var Channel = Manager.GetChannel(channel);
			_Player = Manager.Play(sound, loop: loop, channel: Channel, priority: priority ?? default);
			}

		public SoundEntity(IEntityManager manager, SoundEffect sound, SoundChannel channel = null, Int32? priority = 0, Boolean loop = false, CancellationToken? cancellationToken = null)
			: this(manager, sound, cancellationToken)
			{
			var Manager = manager.Game.Services.GetService<SoundManager>();
			_Player = Manager.Play(sound, loop: loop, channel: channel, priority: priority ?? default);
			}

		protected override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			if (_CancellationToken?.IsCancellationRequested ?? false)
				{
				// Stop looping but let sound finish
				_Player?.Stop(false);
				}
			}

		protected override void OnFinish()
			{
			_Player?.Stop(true);

			base.OnFinish();
			}
		}
	}
