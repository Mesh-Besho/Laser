using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Audio;
using MeshBesho.MonoQB.Entities;
using MeshBesho.MonoQB.Input;
using Laser.Entities;
using Laser.Helpers;

namespace Laser
	{
	internal abstract class OptionsMenuItemEntity : Entity
		{
		public OptionsMenuCodeBlock Menu => Manager as OptionsMenuCodeBlock;

		protected OptionsMenuItemEntity(OptionsMenuCodeBlock menu)
			: base(menu) { }

		internal abstract void Compute();
		}

	internal class OptionsMenuItemEntity<T> : OptionsMenuItemEntity
		{
		private readonly SpriteFont _Font;
		private readonly String _Label;
		private readonly Vector2 _LabelPosition;
		private readonly Vector2 _ValuePosition;
		private readonly Func<GameOptions, T> _Getter;
		private readonly Action<GameOptions, T> _Setter;
		private readonly T[] _Values;
		private readonly Func<T, String> _TextProvider;
		private readonly Func<T, Color> _ColorProvider;

		private readonly SoundEffect _SelectSound;

		private T _Value;
		private Int32 _ValueIndex;
		private String _ValueText;
		private Color _ValueColor;
		private Rectangle _LabelBounds;

		public OptionsMenuItemEntity(OptionsMenuCodeBlock menu, SpriteFont font, String label, Vector2 labelPosition, Vector2 valuePosition, Func<GameOptions, T> getter, Action<GameOptions, T> setter, T[] values, Func<T, String> textProvider = null, Func<T, Color> colorProvider = null)
			: base(menu)
			{
			_Font = font;
			_Label = label;
			_LabelPosition = labelPosition;
			_ValuePosition = valuePosition;
			_Getter = getter;
			_Setter = setter;
			_Values = values;
			_ColorProvider = colorProvider;
			_TextProvider = textProvider;

			_SelectSound = Manager.Content.Load<SoundEffect>("Sounds/FireLaser");

			Compute();
			}

		internal override void Compute()
			{
			_Value = _Getter(Menu.Options);
			_ValueIndex = Array.IndexOf(_Values, _Value);

			if (_ValueIndex == -1)
				{
				_ValueText = "???";
				_ValueColor = ColorHelper.GetVgaColor(4);
				}
			else
				{
				_ValueText = _TextProvider?.Invoke(_Value) ?? _Value?.ToString();
				_ValueColor = _ColorProvider?.Invoke(_Value) ?? Color.White;
				}

			var LabelSize = _Font.MeasureString(_Label);
			_LabelBounds = new Rectangle(_LabelPosition.ToPoint(), LabelSize.ToPoint());
			}

		protected override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

			if (Manager.Game.Input.GetButton(MouseButtons.Primary).IsPressing && _LabelBounds.Contains(Menu.Game.MousePosition))
				OnClick();
			}

		private void OnClick()
			{
			if (_ValueIndex == -1)
				return;

			if (++_ValueIndex >= _Values.Length)
				_ValueIndex = 0;

			_Setter(Menu.Options, _Values[_ValueIndex]);
			Menu.OnOptionChanged();

			Manager.AddEntity(new SoundEntity(Manager, _SelectSound));
			}

		protected override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch)
			{
			spriteBatch.DrawString(_Font, _Label, _LabelPosition, Color.White);
			spriteBatch.DrawString(_Font, _ValueText, _ValuePosition, _ValueColor);
			}
		}
	}