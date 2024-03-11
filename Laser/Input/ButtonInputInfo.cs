using System;
using Microsoft.Xna.Framework.Input;

namespace Laser.Input
	{
	internal struct ButtonInputInfo
		{
		public readonly Keys Key;
		public readonly ButtonState State;
		public readonly Int64 DownTime;

		public ButtonInputInfo(Keys key, ButtonState state, Int64 time = 0)
			{
			Key = key;
			State = state;
			DownTime = time;
			}

		/// <summary>
		/// Return a new <see cref="ButtonInputInfo"/> for the same button, in the given state, and adds <paramref name="deltaTime"/> to <see cref="DownTime"/>.
		/// </summary>
		/// <param name="state">New button state.</param>
		/// <param name="deltaTime">Ticks to add to <see cref="DownTime"/>.</param>
		/// <returns>New instance of <see cref="ButtonInputInfo"/>.</returns>
		public ButtonInputInfo Update(ButtonState state, Int64 deltaTime)
			{
			return new ButtonInputInfo(Key, state, DownTime + deltaTime);
			}

		/// <summary>
		/// Butt is down, either in pressing transition or held pressed.
		/// </summary>
		public Boolean IsDown => State == ButtonState.Pressing || State == ButtonState.Pressed;

		/// <summary>
		/// Key is up, either in releasing transition or left released.
		/// </summary>
		public Boolean IsUp => !IsDown;

		/// <summary>
		/// Key is in the same state as on last update, not in transition.
		/// </summary>
		public Boolean IsStable => State == ButtonState.Pressed || State == ButtonState.Released;
		}
	}
