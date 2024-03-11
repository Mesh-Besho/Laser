using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework.Input;

namespace Laser.Input
	{
	internal class InputStateManager
		{
		private Dictionary<Keys, ButtonInputInfo> _KeyboardStates;

		public InputStateManager()
			{
			_KeyboardStates = new Dictionary<Keys, ButtonInputInfo>();
			}

		public void Update(TimeSpan deltaTime)
			{
			var KeyState = Keyboard.GetState();

			foreach (var keyState in _KeyboardStates.ToArray())
				{
				if (keyState.Value.State == ButtonState.Releasing)
					{
					// If current state is releasing, it is either going to become 'Released' or has been re-pressed and should go to 'Pressing'.
					// Either way this is achieved by removing it from the current states. If it is being re-pressed it will get added in next step.
					_KeyboardStates.Remove(keyState.Key);
					}

				else if (KeyState.IsKeyDown(keyState.Key))
					{
					if (keyState.Value.State == ButtonState.Pressing)
						_KeyboardStates[keyState.Key] = keyState.Value.Update(ButtonState.Pressed, deltaTime.Ticks);

					else if (keyState.Value.State == ButtonState.Pressed)
						_KeyboardStates[keyState.Key] = keyState.Value.Update(ButtonState.Pressed, deltaTime.Ticks);
					}

				else
					{
					// The only remaining possibility is that a key has just been released
					_KeyboardStates[keyState.Key] = keyState.Value.Update(ButtonState.Releasing, 0);
					}
				}

			foreach (var pressedKey in KeyState.GetPressedKeys())
				{
				// Add down time only if not already present
				_KeyboardStates.TryAdd(pressedKey, new ButtonInputInfo(pressedKey, ButtonState.Pressing));
				}
			}

		public ButtonInputInfo GetButton(Keys key)
			{
			if (_KeyboardStates.TryGetValue(key, out var state))
				return state;

			return new ButtonInputInfo(key, ButtonState.Released);
			}
		}
	}
