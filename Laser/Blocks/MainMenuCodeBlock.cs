using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Laser.Entities;

namespace Laser
	{
	internal class MainMenuCodeBlock : EntitiesCodeBlock
		{
		private const Int32 CreditsSeconds = 10;

		private readonly Texture2D _Background;
		private readonly Sprite _StartItemSprite;
		private readonly Sprite _OptionsItemSprite;
		private readonly Sprite _QuitItemSprite;
		private readonly SoundEffect _SelectSound;

		private Single _ElapsedSeconds = 0;

		internal MainMenuCodeBlock(LaserGame game)
			: base(game)
			{
			_Background = game.Content.Load<Texture2D>("Extracted00");
			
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

			_SelectSound = Game.Content.Load<SoundEffect>("Sounds\\Explosion");
			}

		public override Boolean ShowMouse => true;

		internal override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			if (Game.Input.IsPressingProverbialAnyKey)
				_ElapsedSeconds = 0;

			else
				{
				_ElapsedSeconds += (Single)gameTime.ElapsedGameTime.TotalSeconds;

				if (_ElapsedSeconds > CreditsSeconds)
					{
					_ElapsedSeconds = 0;
					ScheduleChild(new CreditsCodeBlock(Game));
					}
				}
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
			{
			spriteBatch.Draw(_Background, graphicsDevice.Viewport.Bounds, Color.White);

			base.Draw(graphicsDevice, spriteBatch, gameTime);
			}

		internal void OnStartPressed()
			{
			OnSomethingPressed();

			var FirstLevel = Game.Options.CheatStartAtLevel ?? (Game.Options.ShowTrainingLevel ? 0 : 1);
			ScheduleChild(new LevelCodeBlock(Game, FirstLevel));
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