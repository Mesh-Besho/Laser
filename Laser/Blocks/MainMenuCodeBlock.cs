using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal class MainMenuCodeBlock : EntitiesCodeBlock
		{
		private const Int32 CreditsSeconds = 10;

		private Texture2D _Background;
		private Sprite _StartItemSprite;
		private Sprite _OptionsItemSprite;
		private Sprite _QuitItemSprite;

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
			var FirstLevel = Game.Options.CheatStartAtLevel ?? (Game.Options.ShowTrainingLevel ? 0 : 1);
			ScheduleChild(new LevelCodeBlock(Game, FirstLevel));
			}

		internal void OnOptionsPressed()
			{
			}

		internal void OnQuitPressed()
			{
			Finish();
			}
		}
	}