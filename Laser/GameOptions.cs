using System;

namespace Laser
	{
	internal class GameOptions
		{
		public MouseStyles MouseStyle { get; set; }

		public Boolean IsMouseCrosshairEnabled => MouseStyle.HasFlag(MouseStyles.Crosshair);
		public Boolean IsMouseCursorEnabled => MouseStyle.HasFlag(MouseStyles.Cursor);

		public GameOptions()
			{
			MouseStyle = MouseStyles.Cursor | MouseStyles.Crosshair;
			}
		}
	}
