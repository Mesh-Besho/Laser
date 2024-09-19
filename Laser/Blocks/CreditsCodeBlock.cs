using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MeshBesho.MonoQB.Blocks;
using MeshBesho.MonoQB.Entities;
using Laser.Helpers;

namespace Laser
	{
	internal class CreditsCodeBlock : EntitiesCodeBlock
		{
		private struct CreditsLine
			{
			public CreditsLine(String text, Int32 x, Int32 y, SpriteFont font, Int32 vgaColor)
				{
				Text = text;
				Position = new Vector2(x, y);
				Font = font;
				Color = ColorHelper.GetVgaColor(vgaColor);
				}

            public String Text;
			public Vector2 Position;
			public SpriteFont Font;
			public Color Color;
			}

		public new LaserGame Game => (LaserGame)base.Game;

		private Texture2D _Background;
		private CreditsLine[][] _Screens;
		private Int32 _ScreenIndex = 0;
		private Int32 _LineIndex = -1;

		public CreditsCodeBlock(LaserGame game)
			: base(game)
			{
			_Background = game.Content.Load<Texture2D>("Extracted13");

			_Screens = game.Options.IsStrictClassicMode
				? GetCreditsClassic()
				: GetCreditsModern();
			}

		private CreditsLine[][] GetCreditsClassic()
			{
			return 
				[
					[
					new CreditsLine("L - A - S - E - R", 84, 90, Game.EgaBoldFont, 9),
					],
					[
					new CreditsLine("PROGRAMMING and GRAPHICS", 56, 80, Game.EgaBoldFont,9),
					new CreditsLine("Ashley Oliver", 100, 90, Game.EgaItalicFont, 12),
					],
					[
					new CreditsLine("SOUND and LEVELS", 88, 80, Game.EgaBoldFont, 9),
					new CreditsLine("Graham Street", 101, 90, Game.EgaItalicFont, 12),
					],
					[
					new CreditsLine("PRE-RELASE TESTING", 80, 80, Game.EgaBoldFont, 9),
					new CreditsLine("Adam Sinicki", 104, 90, Game.EgaItalicFont, 12),
					],
					[
					new CreditsLine("Uses DirectQB Library", 68, 80, Game.EgaFont, 9),
					new CreditsLine("by Angelo Mottola", 84, 90, Game.EgaFont, 9),
					],
					[
					new CreditsLine("(C) 2001, Interplanitary Productions", 10, 90, Game.EgaBoldItalicFont, 10),
					],
					[
					new CreditsLine("Please visit", 104, 80, Game.EgaFont, 2),
					new CreditsLine("www.keeble46.freeserve.co.uk", 40, 90, Game.EgaBoldItalicFont, 10),
					new CreditsLine("for latest upgrades", 76, 100, Game.EgaFont, 2),
					],
				];
			}

		private CreditsLine[][] GetCreditsModern()
			{
			var MusicCreditsNames = Game.StorageManager.Assets.ListFiles("Music")
				.Where(f => f.Path.EndsWith(".mi"))
				.Select(f => Game.MusicManager.LoadMetadata(f))
				.Select(m => m.Artist)
				.Distinct()
				.Order()
				.ToArray();

			var MusicCredits = MusicCreditsNames
				.Select((a, i) => new CreditsLine(a, -1, (90 - MusicCreditsNames.Length * 5) + i * 10, Game.EgaItalicFont, 12))
				.ToArray();

			return
				[
					[
					new CreditsLine("L - A - S - E - R", -1, 90, Game.EgaBoldFont, 9),
					],
					[
					new CreditsLine("PROGRAMMING and GRAPHICS", -1, 80, Game.EgaBoldFont,9),
					new CreditsLine("Ashley Oliver", -1, 90, Game.EgaItalicFont, 12),
					],
					[
					new CreditsLine("SOUND and LEVELS", -1, 80, Game.EgaBoldFont, 9),
					new CreditsLine("Graham Street", -1, 90, Game.EgaItalicFont, 12),
					],
					[
					new CreditsLine("MUSIC", -1, 80 - MusicCredits.Length * 5, Game.EgaBoldFont, 9),
					.. MusicCredits
					],
					[
					new CreditsLine("Visit", -1, 80, Game.EgaFont, 2),
					new CreditsLine("www.meshbesho.games", -1, 90, Game.EgaFont, 10),
					new CreditsLine("for news and updates!", -1, 100, Game.EgaFont, 2),
					],
				];
			}

		protected override void OnStart()
			{
			base.OnStart();

			Next();
			}

		protected override void DestroyEntity(Entity entity)
			{
			base.DestroyEntity(entity);

			// The ShinyTextEntity destroys and replaces itself with TextEntity when the animation finishes.
			// We can intercept this and use it to advance tothe next line and/or screen.

			if (entity is ShinyTextEntity)
				Next();
			}

		private void Next()
			{
			_LineIndex++;

			// Count one more step than there actually are lines on each screen. The last step is a 2 second delay.

			if (_LineIndex == _Screens[_ScreenIndex].Length)
				{
				AddEntity(new DelayedActionEntity(this, TimeSpan.FromSeconds(2), m => Next()));
				return;
				}

			if (_LineIndex > _Screens[_ScreenIndex].Length)
				{
				_ScreenIndex++;
				_LineIndex = 0;

				if (_ScreenIndex >= _Screens.Length)
					{
					FinishQueue();
					return;
					}

				else
					{
					// Only clear the entities if it's not the last screen, to improve outgoing transition
					ClearEntities();
					}
				}

			ScheduleLine(_ScreenIndex, _LineIndex);
			}

		private void ScheduleLine(Int32 screenIndex, Int32 lineIndex)
			{
			var Screen = _Screens[screenIndex];
			var Line = Screen[lineIndex];

			var Position = Line.Position;

			if (Position.X == -1)
				Position = new Vector2((320 / 2) - ((Int32)Line.Font.MeasureString(Line.Text).X / 2), Position.Y);

			AddEntity(new ShinyTextEntity(this, Line.Text, Position, Line.Font, Line.Color));
			}

		protected override void Update(GameTime gameTime)
			{
			if (Game.Input.IsPressingProverbialAnyKey)
				{
				FinishQueue(true);
				return;
				}

			base.Update(gameTime);
			}

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
			{
			spriteBatch.Draw(_Background, Vector2.Zero, Color.White);

			base.Draw(graphicsDevice, spriteBatch, gameTime);
			}
		}
	}