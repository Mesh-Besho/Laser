using System;

namespace Laser
	{
	internal class LogoModernCodeBlock : BitmapCodeBlock
		{
		public LogoModernCodeBlock(LaserGame game)
			: base(game, "MeshBesho")
			{
			FadeInTime = TimeSpan.FromSeconds(0.5f);
			FadeOutTime = TimeSpan.FromSeconds(0.5f);
			HoldTime = TimeSpan.FromSeconds(1.5f);
			}
		}
	}
