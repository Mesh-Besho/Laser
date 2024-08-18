using System;

namespace Laser
	{
	internal class GameHelper
		{
		internal static Double CalculateInOutTransitionState(Double inTime, Double holdTime, Double outTime, Double elapsedTime)
			{
			if (elapsedTime <= 0)
				return 0;

			if (elapsedTime >= inTime + holdTime + outTime)
				return 0;

			if(elapsedTime >= inTime + holdTime)
				return 1d - (elapsedTime - (inTime + holdTime)) / outTime;

			if (elapsedTime > inTime)
				return 1;
			
			return elapsedTime / inTime;
			}
		}
	}