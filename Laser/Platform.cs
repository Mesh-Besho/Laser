using System;
using System.IO;

namespace Laser
	{
	internal static class Platform
		{
		public static void Initialize()
			{
			Directory.CreateDirectory(GetUserDataPath());
			}

		public static string GetUserDataPath()
			{
			return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Interplanitary Productions", "Laser");
			}
		}
	}
