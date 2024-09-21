using MeshBesho.MonoQB.Blocks;

namespace Laser
	{
	internal class LogoClassicCodeBlock : StarfieldBitmapCodeBlock
		{
		public LogoClassicCodeBlock(LaserGame game)
			: base(game, "Extracted02")
			{
			}

		public override CodeBlockMouseMode MouseMode => CodeBlockMouseMode.SystemHidden;
		}
	}
