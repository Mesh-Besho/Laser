using System;

namespace Laser
	{
	internal static class RandomHelper
		{
		public static Boolean NextBoolean(this Random random, Single probability = 0.5f)
			{
			return random.NextSingle() >= probability;
			}
		}
	}
