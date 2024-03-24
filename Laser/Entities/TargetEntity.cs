using Microsoft.Xna.Framework;
using Laser.Helpers;

namespace Laser.Entities
	{
	internal class TargetEntity : TargetBaseEntity
		{
		public TargetEntity(LevelCodeBlock level, NewTargetLevelInstruction instruction = null)
			: base(level, "Target", instruction)
			{
			if (Manager.Game.Options.Difficulty == DifficultyLevel.Hard)
				HitPoints += 4;

			else if (Manager.Game.Options.Difficulty == DifficultyLevel.Medium)
				HitPoints += 2;

			Score = HitPoints * 100;
			}

		protected override Color GetDrawTint() => ColorHelper.GetVgaColor(HitPoints + 8);
		}
	}
