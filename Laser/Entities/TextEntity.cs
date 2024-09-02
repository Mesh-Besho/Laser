using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MeshBesho.MonoQB.Entities;
using MeshBesho.MonoQB.Graphics;
using MeshBesho.MonoQB.Storage.Save;
using Laser.Helpers;

namespace Laser.Entities
	{
	internal class TextEntity : Entity, IPersistableEntity
		{
		public static readonly Guid TypeId = Guid.Parse("98D1E2A2-22F7-4D0C-A1D6-C6479407BE82");

		public LaserGame Game => (LaserGame)Manager.Game;

		public const Int32 Center = -1;

		public String Text => _Text;

		private readonly String _Text;
		private readonly Vector2 _Position;
		private readonly SpriteFont _Font;
		private readonly Color _Color;
		private readonly Boolean _Effect3D;

		public Rectangle Bounds { get; }
		public Int32? OverrideDrawZ { get; set; }

		public TextEntity(IEntityManager manager, String text, Int32 x, Int32 y, SpriteFont font, Int32 vgaColor, Boolean effect3D = false)
			: this(manager, text, new Vector2(x, y), font, ColorHelper.GetVgaColor(vgaColor), effect3D) { }

		public TextEntity(IEntityManager manager, String text, Vector2 position, SpriteFont font, Int32 vgaColor, Boolean effect3D = false)
			: this(manager, text, position, font, ColorHelper.GetVgaColor(vgaColor), effect3D) { }

		public TextEntity(IEntityManager manager, String text, Int32 x, Int32 y, SpriteFont font, Color color, Boolean effect3D = false)
			: this(manager, text, new Vector2(x, y), font, color, effect3D) { }

		public TextEntity(IEntityManager manager, String text, Vector2 position, SpriteFont font, Color color, Boolean effect3D = false)
			: base(manager)
			{
			_Text = text;
			_Position = position;
			_Font = font;
			_Color = color;
			_Effect3D = effect3D;

			var Size = font.MeasureString(text);

			if (_Position.X == Center)
				_Position.X = (Int32)((320f / 2f) - (Size.X / 2f));

			if (_Position.Y == Center)
				_Position.Y = (Int32)((200f / 2f) - (Size.Y / 2f));

			Bounds = CalculateBounds(position, Size);
			}

		public TextEntity(SaveFileSection data, IEntityLoadContext loadContext)
			: base(loadContext.Get<IEntityManager>())
			{
			_Text = data.GetString("T");
			_Position = data.GetVector2("P");
			_Font = GetFont(loadContext.Get<LaserGame>(), data.GetString("F"));
			_Color = data.GetColor("C");
			_Effect3D = data.GetBoolean("3D");

			var Size = data.GetVector2("S");
			Bounds = CalculateBounds(_Position, Size);
			}

		public SaveFileSection SaveState()
			{
			var Data = new SaveFileSection(TypeId);

			Data.SetString("T", _Text);
			Data.SetColor("C", _Color);
			Data.SetVector2("P", _Position);
			Data.SetString("F", GetFontName(Game, _Font));
			Data.SetVector2("S", Bounds.Size.ToVector2());
			Data.SetBoolean("3D", _Effect3D);

			return Data;
			}

		private static Rectangle CalculateBounds(Vector2 position, Vector2 size) => new Rectangle((Int32)position.X, (Int32)position.Y, (Int32)size.X, (Int32)size.Y);

		public override Int32 DrawZ => OverrideDrawZ ?? LevelCodeBlock.LayerText;

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			if (_Effect3D)
				spriteBatch.DrawString3D(_Font, _Text, (Int32)_Position.X, (Int32)_Position.Y, _Color);

			else
				spriteBatch.DrawString(_Font, _Text, _Position, _Color);
			}

		private static SpriteFont GetFont(LaserGame game, String font)
			{
			if (font == nameof(LaserGame.EgaFont))
				return game.EgaFont;

			if (font == nameof(LaserGame.EgaBoldFont))
				return game.EgaBoldFont;

			if (font == nameof(LaserGame.EgaItalicFont))
				return game.EgaItalicFont;

			if (font == nameof(LaserGame.EgaBoldItalicFont))
				return game.EgaBoldItalicFont;

			if (font == nameof(LaserGame.GameFont))
				return game.GameFont;

			return game.SystemFont;
			}

		private static String GetFontName(LaserGame game, SpriteFont font)
			{
			if (ReferenceEquals(font, game.EgaFont))
				return nameof(LaserGame.EgaFont);

			if (ReferenceEquals(font, game.EgaBoldFont))
				return nameof(LaserGame.EgaBoldFont);

			if (ReferenceEquals(font, game.EgaItalicFont))
				return nameof(LaserGame.EgaItalicFont);

			if (ReferenceEquals(font, game.EgaBoldItalicFont))
				return nameof(LaserGame.EgaBoldItalicFont);

			if (ReferenceEquals(font, game.GameFont))
				return nameof(LaserGame.GameFont);

			if (ReferenceEquals(font, game.SystemFont))
				return nameof(LaserGame.SystemFont);

			return String.Empty;
			}
		}
	}
