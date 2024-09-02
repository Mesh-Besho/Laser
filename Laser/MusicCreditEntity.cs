using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MeshBesho.MonoQB.Entities;
using MeshBesho.MonoQB.Graphics;
using MeshBesho.MonoQB.Music;

namespace Laser
	{
	internal class MusicCreditEntity : Entity
		{
		private readonly LaserGame _Game;
		private readonly MusicSong _Song;

		public MusicCreditEntity(IEntityManager manager, LaserGame game, MusicSong song)
			: base(manager)
			{
			_Game = game;
			_Song = song;

			SetDisplayText($"♫ {song.Title} by {song.Artist}\n{song.Attribution}".TrimEnd());
			}

		private String _SongDisplayText;
		private Double _SongDisplayTime;
		private const Double _SongDisplayHoldDuration = 4;
		private const Double _SongDisplayTransitionDuration = 0.4d;
		private const Int32 _SongDisplayBoxPadding = 8;
		private const Int32 _SongDisplayBoxMargin = 8;

		private void SetDisplayText(String text)
			{
			_SongDisplayText = text;
			_SongDisplayTime = _SongDisplayHoldDuration + (_SongDisplayTransitionDuration * 2);
			}

		protected override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			_SongDisplayTime = Math.Max(0d, _SongDisplayTime - gameTime.ElapsedGameTime.TotalSeconds);
			}

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			if (_SongDisplayTime <= 0)
				return;

			var Font = _Game.SystemFont;
			var ScreenSize = graphicsDevice.Viewport.Bounds.Size;
			var TextSize = Font.MeasureString(_SongDisplayText);

			var BackBounds = new Rectangle(
				ScreenSize.X - 1 - (Int32)TextSize.X - (_SongDisplayBoxPadding * 2) - _SongDisplayBoxMargin,
				ScreenSize.Y - 1 - (Int32)TextSize.Y - (_SongDisplayBoxPadding * 2) - _SongDisplayBoxMargin,
				(Int32)TextSize.X + (_SongDisplayBoxPadding * 2),
				(Int32)TextSize.Y + (_SongDisplayBoxPadding * 2));

			// Apply transition
			var ElapsedTime = _SongDisplayHoldDuration + (_SongDisplayTransitionDuration * 2) - _SongDisplayTime;
			var TransitionState = MathHelper.SmoothStep(0, 1, (Single)GameHelper.CalculateInOutTransitionState(_SongDisplayTransitionDuration, _SongDisplayHoldDuration, _SongDisplayTransitionDuration, ElapsedTime));
			BackBounds.X = (Int32)(ScreenSize.X - (TransitionState * (ScreenSize.X - BackBounds.X)));

			var TextPoint = new Vector2(BackBounds.X + _SongDisplayBoxPadding, BackBounds.Y + _SongDisplayBoxPadding);
			spriteBatch.FillRectangle(Manager.Game.Pen, BackBounds, Color.White * 0.75f * TransitionState);
			spriteBatch.DrawString(Font, _SongDisplayText, TextPoint, Color.Black * TransitionState);
			}
		}
	}
