namespace Laser
	{
	public enum CodeBlockMouseMode
		{
		/// <summary>
		/// Let the system handle the mouse. Cursor is visible.
		/// </summary>
		SystemCursor,

		/// <summary>
		/// Let the system handle the mouse, but hide the cursor when over game window.
		/// </summary>
		SystemHidden,

		/// <summary>
		/// Capture the mouse within the game window, and do not show a cursor.
		/// </summary>
		Captured
		}
	}
