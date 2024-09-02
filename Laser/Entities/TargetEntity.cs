using System;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using MeshBesho.MonoQB.Storage.Save;
using Laser.Helpers;

namespace Laser.Entities
	{
	[Guid("87457FD1-80A3-4178-8B6C-AD50438D3C5D")]
	internal class TargetEntity : TargetBaseEntity, IPersistableEntity
		{
		public TargetEntity(LevelCodeBlock level, NewTargetLevelInstruction instruction = null)
			: base(level, "Target", instruction)
			{
			if (Level.Game.Options.Difficulty == DifficultyLevel.Hard)
				HitPoints += 4;

			else if (Level.Game.Options.Difficulty == DifficultyLevel.Medium)
				HitPoints += 2;
			
			Score = HitPoints * 100;
			}

		public TargetEntity(SaveFileSection data, IEntityLoadContext loadContext)
			: base(data, loadContext, "Target")
			{
			}

		protected override Color GetDrawTint() => ColorHelper.GetVgaColor(HitPoints + 8);
		}
	}
