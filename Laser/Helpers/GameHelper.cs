using System;
using MeshBesho.MonoQB.Storage;

namespace Laser
	{
	internal static class GameHelper
		{
		internal static Double CalculateInOutTransitionState(Double inTime, Double holdTime, Double outTime, Double elapsedTime)
			{
			if (elapsedTime <= 0)
				return 0;

			if (elapsedTime >= inTime + holdTime + outTime)
				return 0;

			if (elapsedTime >= inTime + holdTime)
				return 1d - (elapsedTime - (inTime + holdTime)) / outTime;

			if (elapsedTime > inTime)
				return 1;

			return elapsedTime / inTime;
			}

		internal static void AddDynamicForClassic(this StorageContentManager content, String assetName)
			{
			var ClassicName = assetName + "_Classic";
			var ModernName = assetName + "_Modern";

			content.AddDynamic(assetName, n => ((LaserGame)content.Game).Options.IsStrictClassicMode ? ClassicName : ModernName);
			}
		}
	}
