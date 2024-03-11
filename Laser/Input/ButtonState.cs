namespace Laser.Input
	{
	internal enum ButtonState
		{
		/// <summary>
		/// Stable released state
		/// </summary>
		Released = 0,

		/// <summary>
		/// Released to pressed transition.
		/// </summary>
		Pressing = 1,
		
		/// <summary>
		/// Stable pressed state.
		/// </summary>
		Pressed = 2,

		/// <summary>
		/// Pressed to released transition.
		/// </summary>
		Releasing = 3,
		}
	}
