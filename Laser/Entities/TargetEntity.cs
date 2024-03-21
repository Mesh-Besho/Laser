using Microsoft.Xna.Framework;
using Laser.Helpers;

namespace Laser.Entities
	{
	internal class TargetEntity : TargetBaseEntity
		{
		public TargetEntity(LevelCodeBlock level, NewTargetLevelInstruction instruction = null)
			: base(level, "Target", instruction)
			{
			Score = HitPoints * 100;
			}

		protected override Color GetDrawTint() => ColorHelper.GetVgaColor(HitPoints + 8);
		}
	}
