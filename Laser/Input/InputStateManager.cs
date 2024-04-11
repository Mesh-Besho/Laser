using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;

namespace Laser.Input
	{
	internal static class InputExtensions
		{
		public static Boolean IsButtonDown(this MouseState state, MouseButtons button)
			{
			if (button == MouseButtons.Primary)
				return state.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed;

			if (button == MouseButtons.Secondary)
				return state.RightButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed;

			return false;
			}

		public static MouseButtons[] GetPressedButtons(this MouseState state)
			{
			var Output = new List<MouseButtons>(2);

			if (state.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed)
				Output.Add(MouseButtons.Primary);

			if (state.RightButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed)
				Output.Add(MouseButtons.Secondary);

			return Output.ToArray();
			}
		}

	internal struct SimplifiedTouchState
		{
		private Boolean _Left;
		private Boolean _Right;

		public SimplifiedTouchState(Boolean left, Boolean right) 
			{
			_Left = left;
			_Right = right;
			}

		internal Boolean IsPressed(MouseButtons k)
			{
			if (k == MouseButtons.Primary)
				return _Left;

			if (k == MouseButtons.Secondary)
				return _Right;

			return false;
			}

		internal MouseButtons[] GetPressedKeys()
			{
			if (_Left && _Right)
				return new MouseButtons[] { MouseButtons.Primary, MouseButtons.Secondary };

			if (_Left)
				return new MouseButtons[] { MouseButtons.Primary };

			if (_Right)
				return new MouseButtons[] { MouseButtons.Primary };

			return Array.Empty<MouseButtons>();
			}
		}

	internal class InputStateManager
		{
		private readonly LaserGame _Game;

		private Dictionary<Keys, ButtonInputInfo> _KeyboardButtonStates;
		private Dictionary<MouseButtons, ButtonInputInfo> _MouseButtonStates;
		private Dictionary<HardwareButton, ButtonInputInfo> _HardwareButtonStates;

		public Point MousePosition { get; private set; }
		public Boolean MouseCaptured => _MouseCaptureWindow != null;
		private GameWindow _MouseCaptureWindow;

		private Int32 _TouchPrimaryId = -1;
		private Int32 _TouchDownCount = 0;

		private static readonly ButtonInputInfo _DefaultInfo = new ButtonInputInfo(ButtonState.Released);

		public InputStateManager(LaserGame game)
			{
			_Game = game;

			_KeyboardButtonStates = new Dictionary<Keys, ButtonInputInfo>();
			_MouseButtonStates = new Dictionary<MouseButtons, ButtonInputInfo>();
			_HardwareButtonStates = new Dictionary<HardwareButton, ButtonInputInfo>();

			//TouchPanel.EnableMouseTouchPoint = true;
			}

		public void CaptureMouse(GameWindow window)
			{
			if (ReferenceEquals(window, _MouseCaptureWindow))
				return;

			if (window == null)
				throw new ArgumentNullException(nameof(window));

			// Set the mouse to the center of the window now so that the update code later doesn't potentially start with a large jump
			Mouse.SetPosition(window.ClientBounds.Width / 2, window.ClientBounds.Height / 2);

			_MouseCaptureWindow = window;
			}

		public void ReleaseMouse()
			{
			if (_MouseCaptureWindow == null)
				return;

			// Set the mouse to actually be where we were 'pretending' it was, so cursor doesn't jump
			Mouse.SetPosition(MousePosition.X, MousePosition.Y);

			_MouseCaptureWindow = null;
			}

		public void Update(TimeSpan deltaTime)
			{
			var KeyState = Keyboard.GetState();
			UpdateButtons(_KeyboardButtonStates, KeyState, v => v.GetPressedKeys(), (s, v) => s.IsKeyDown(v), deltaTime);

			if (Platform.IsMobile)
				{
				var TouchState = TouchPanel.GetState();

				foreach(var tap in TouchState)
					{
					if (tap.State == TouchLocationState.Pressed)
						{
						Debug.WriteLine($"Touch {tap.Id} is {tap.State} at {tap.Position}");
						_TouchDownCount++;

						if (_TouchDownCount == 1)
							{
							Debug.WriteLine($"Touch {tap.Id} became primary");
							// First touch down
							_TouchPrimaryId = tap.Id;
							}
						}

					else if (tap.State == TouchLocationState.Released)
						{
						Debug.WriteLine($"Touch {tap.Id} is {tap.State} at {tap.Position}");
						_TouchDownCount--;

						if (tap.Id == _TouchPrimaryId)
							{
							Debug.WriteLine($"Touch {tap.Id} lost primary status");
							_TouchPrimaryId = -1;
							}
						}

					if (tap.Id == _TouchPrimaryId && (tap.State == TouchLocationState.Pressed || tap.State == TouchLocationState.Moved))
						{
						var NewMousePosition = _Game.ScreenToViewport(tap.Position.ToPoint());

						if (NewMousePosition != MousePosition)
							{
							Debug.WriteLine($"Touch {tap.Id} moves mouse to {tap.Position}");
							MousePosition = NewMousePosition;
							}
						}
					}

				var SimpleTouchState = new SimplifiedTouchState(_TouchPrimaryId != -1, _TouchDownCount >= 3);
				UpdateButtons(_MouseButtonStates, SimpleTouchState, v => v.GetPressedKeys(), (v, k) => v.IsPressed(k), deltaTime);
				}

			else
				{
				var MouseState = Mouse.GetState();
				UpdateButtons(_MouseButtonStates, MouseState, v => v.GetPressedButtons(), (s, v) => s.IsButtonDown(v), deltaTime);

				if (MouseCaptured)
					{
					var Middle = new Point(_MouseCaptureWindow.ClientBounds.Width / 2, _MouseCaptureWindow.ClientBounds.Height / 2);
					var Diff = MouseState.Position - Middle;

					MousePosition = new Point(Math.Clamp(MousePosition.X + Diff.X, 0, _MouseCaptureWindow.ClientBounds.Width - 1), Math.Clamp(MousePosition.Y + Diff.Y, 0, _MouseCaptureWindow.ClientBounds.Height - 1));
					Mouse.SetPosition(Middle.X, Middle.Y);
					}

				else
					MousePosition = _Game.ScreenToViewport(MouseState.Position);
				}

#if ANDROID
			// MonoGame captures the back button and translates it to 'back' on the gamepad for some reason. Translate this back,
			var PadState = GamePad.GetState(0);
			UpdateButtons(_HardwareButtonStates, PadState.IsButtonDown(Buttons.Back), v => v ? new[] { HardwareButton.Back } : Array.Empty<HardwareButton>(), (v, k) => k == HardwareButton.Back ? v : false, deltaTime);
#endif
			}

		private void UpdateButtons<TEnum, TState>(Dictionary<TEnum, ButtonInputInfo> existingState, TState newState, Func<TState, TEnum[]> getAllPressed, Func<TState, TEnum, Boolean> isPressed, TimeSpan deltaTime)
			{
			foreach (var keyState in existingState.ToArray())
				{
				if (keyState.Value.State == ButtonState.Releasing)
					{
					// If current state is releasing, it is either going to become 'Released' or has been re-pressed and should go to 'Pressing'.
					// Either way this is achieved by removing it from the current states. If it is being re-pressed it will get added in next step.
					existingState.Remove(keyState.Key);
					}

				else if (isPressed(newState, keyState.Key))
					{
					if (keyState.Value.State == ButtonState.Pressing)
						existingState[keyState.Key] = keyState.Value.Update(ButtonState.Pressed, deltaTime.Ticks);

					else if (keyState.Value.State == ButtonState.Pressed)
						existingState[keyState.Key] = keyState.Value.Update(ButtonState.Pressed, deltaTime.Ticks);
					}

				else
					{
					// The only remaining possibility is that a key has just been released
					existingState[keyState.Key] = keyState.Value.Update(ButtonState.Releasing, 0);
					}
				}

			foreach (var pressedKey in getAllPressed(newState))
				{
				// Add down time only if not already present
				existingState.TryAdd(pressedKey, new ButtonInputInfo(ButtonState.Pressing));
				}
			}

		public ButtonInputInfo GetButton(HardwareButton button)
			{
			if (_HardwareButtonStates.TryGetValue(button, out var state))
				return state;

			return _DefaultInfo;
			}

		public ButtonInputInfo GetButton(Keys button)
			{
			if (_KeyboardButtonStates.TryGetValue(button, out var state))
				return state;

			return _DefaultInfo;
			}

		public ButtonInputInfo GetButton(MouseButtons button)
			{
			if (_MouseButtonStates.TryGetValue(button, out var state))
				return state;

			return _DefaultInfo;
			}

		internal IDictionary<Keys, ButtonInputInfo> GetKeyboard() => _KeyboardButtonStates;

		/// <summary>
		/// User is pressing (previously unpressed) the proverbial 'Any' key, as in most keyboard keys, mouse buttons, gamepad buttons,
		/// anything that could indicate a wish to skip or proceed past something.
		/// </summary>
		public Boolean IsPressingProverbialAnyKey
			{
			get
				{
				if (_KeyboardButtonStates.Values.Any(b => b.State == ButtonState.Pressing))
					return true;

				if (_MouseButtonStates.Values.Any(b => b.State == ButtonState.Pressing))
					return true;

				return false;
				}
			}
		}
	}
