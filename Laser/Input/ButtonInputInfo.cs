using System;

namespace Laser.Input
	{
	internal struct ButtonInputInfo
		{
		public readonly ButtonState State;
		public readonly Int64 DownTime;

		public ButtonInputInfo(ButtonState state, Int64 time = 0)
			{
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
			return new ButtonInputInfo(state, DownTime + deltaTime);
			}

		/// <summary>
		/// Button is currently transitioning from released to pressed.
		/// </summary>
		public Boolean IsPressing => State == ButtonState.Pressing;

		/// <summary>
		/// Button is down, either in pressing transition or held pressed.
		/// </summary>
		public Boolean IsDown => State == ButtonState.Pressing || State == ButtonState.Pressed;

		/// <summary>
		/// Button is up, either in releasing transition or left released.
		/// </summary>
		public Boolean IsUp => !IsDown;

		/// <summary>
		/// Button is in the same state as on last update, not in transition.
		/// </summary>
		public Boolean IsStable => State == ButtonState.Pressed || State == ButtonState.Released;
		}
	}
