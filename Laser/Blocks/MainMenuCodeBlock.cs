using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using MeshBesho.MonoQB.Music;
using MeshBesho.MonoQB.Graphics;
using MeshBesho.MonoQB.Blocks;
using MeshBesho.MonoQB.Blocks.Transitions;
using MeshBesho.MonoQB.Entities;
using Laser.Entities;

namespace Laser
	{
	internal class MainMenuCodeBlock : EntitiesCodeBlock
		{
		public new LaserGame Game => (LaserGame)base.Game;

		private const Int32 CreditsSeconds = 10;

		private Texture2D _Background;

		private readonly Sprite _StartItemSprite;
		private readonly Sprite _OptionsItemSprite;
		private readonly Sprite _QuitItemSprite;
		private readonly SoundEffect _SelectSound;
		private readonly TransitionFactory _IdleTransition;
		private readonly MusicSong _Music;

		private Single _ElapsedSeconds;
		private Boolean _IdleMode;

		internal MainMenuCodeBlock(LaserGame game)
			: base(game)
			{
			_IdleTransition = (a, b) => new CrossFadeTransitionCodeBlock(a, b, TimeSpan.FromSeconds(0.5));

			// Triggers background load according to class or modern mode
			OnOptionsSaved();

			var ItemsTexture = game.Content.Load<Texture2D>("MainMenu");

			// Texture: (0, 0), (101, 30)
			// Draw: (108, 86)
			_StartItemSprite = new Sprite(ItemsTexture, Vector2.Zero, Vector2.Zero, new Vector2(101, 30), 2);

			// Texture: (0, 30), (101, 29)
			// Draw: (108, 120)
			_OptionsItemSprite = new Sprite(ItemsTexture, Vector2.Zero, new Vector2(0, 30), new Vector2(101, 29), 2);

			// Texture: (0, 59), (73, 32)
			// Draw: (118, 155)
			_QuitItemSprite = new Sprite(ItemsTexture, Vector2.Zero, new Vector2(0, 59), new Vector2(73, 32), 2);

			AddEntity(new HoverMenuItemEntity(this, new Vector2(108, 86), _StartItemSprite, OnStartPressed));
			AddEntity(new HoverMenuItemEntity(this, new Vector2(108, 120), _OptionsItemSprite, OnOptionsPressed));
			AddEntity(new HoverMenuItemEntity(this, new Vector2(118, 155), _QuitItemSprite, OnQuitPressed));

			_SelectSound = Game.Content.Load<SoundEffect>("Sounds/Explosion");
			_Music = Game.MusicManager.Load("MenuMusic");

			Game.Options.Saved += OnOptionsSaved;
			}

		protected override void OnStart()
			{
			base.OnStart();

			// Start playing menu music. We don't keep posession of the player and we don't worry about stopping it again,
			// because choosing play will start the level music anyway, and we want the menu music to conitnue through the options
			// screen and idle screens.

			Game.MusicManager.Play(_Music);
			}

		protected override void OnFinish()
			{
			Game.Options.Saved -= OnOptionsSaved;

			base.OnFinish();
			}

		protected override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			if (Game.Input.IsPressingProverbialAnyKey)
				_ElapsedSeconds = 0;

			else
				{
				_ElapsedSeconds += (Single)gameTime.ElapsedGameTime.TotalSeconds;

				if (_ElapsedSeconds > CreditsSeconds)
					OnIdleTrigger();
				}
			}

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
			{
			spriteBatch.Draw(_Background, graphicsDevice.Viewport.Bounds, Color.White);

			base.Draw(graphicsDevice, spriteBatch, gameTime);
			}

		private void OnOptionsSaved()
			{
			// Redirection for classic or modern is set in LaserGame constructor
			_Background = Game.Content.Load<Texture2D>("Graphics/Title");
			}

		private void OnIdleTrigger()
			{
			var CurrentIdleTransition = Game.Options.IsStrictClassicMode
				? null
				: _IdleTransition;

			if (!_IdleMode || Game.Options.IsStrictClassicMode)
				ScheduleChild(new CreditsCodeBlock(Game), CurrentIdleTransition, CurrentIdleTransition);

			else
				ScheduleChild(new ScoreboardCodeBlock(Game, TimeSpan.FromSeconds(10)), CurrentIdleTransition, CurrentIdleTransition);

			_ElapsedSeconds = 0;
			_IdleMode = !_IdleMode;
			}

		internal void OnStartPressed()
			{
			OnSomethingPressed();

			var NewSession = Session.CreateDefault(Game);
			ScheduleChild(new LevelCodeBlock(Game, NewSession));

			_IdleMode = false;
			}

		internal void OnOptionsPressed()
			{
			OnSomethingPressed();
			ScheduleChild(new OptionsMenuCodeBlock(Game));
			}

		internal void OnQuitPressed()
			{
			Finish();
			}

		private void OnSomethingPressed()
			{
			AddEntity(new SoundEntity(this, _SelectSound));
			}
		}
	}