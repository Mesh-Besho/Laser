using System;
using Microsoft.Xna.Framework;
using Laser.Helpers;

namespace Laser.Entities
	{
	internal class TargetEntity : TargetBaseEntity
		{
		public static readonly Guid TypeId = Guid.Parse("87457FD1-80A3-4178-8B6C-AD50438D3C5D");

		public TargetEntity(LevelCodeBlock level, NewTargetLevelInstruction instruction = null)
			: base(level, "Target", instruction)
			{
			if (Manager.Game.Options.Difficulty == DifficultyLevel.Hard)
				HitPoints += 4;

			else if (Manager.Game.Options.Difficulty == DifficultyLevel.Medium)
				HitPoints += 2;

			Score = HitPoints * 100;
			}

		public TargetEntity(SaveFileSection data, StateDependencyResolver dependencyResolver)
			: base(data, dependencyResolver, "Target")
			{
			}

		internal override SaveFileSection SaveState()
			{
			var Data = new SaveFileSection(TypeId);
			SaveState(Data);
			return Data;
			}

		protected override Color GetDrawTint() => ColorHelper.GetVgaColor(HitPoints + 8);
		}
	}
