using System;
using System.IO;

namespace Laser
	{
	public static class Platform
		{
		private static String _UserDataPath;

		public static void Initialize()
			{
			Directory.CreateDirectory(GetUserDataPath());
			}

		public static Boolean IsMobile
			{
			get
				{
#if ANDROID
				return true;
#else
				return false;
#endif
				}
			}

		public static String GetUserDataPath()
			{
			if (_UserDataPath == null)
				{
				_UserDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
#if !ANDROID
				// Android data directory is already specific to the app. For other platforms, need to add more discriminators.
				_UserDataPath = Path.Combine(_UserDataPath, "Mesh Besho", "Laser");
#endif
				Directory.CreateDirectory(_UserDataPath);
				}

			return _UserDataPath;
			}

		public static Byte[] GetAssetBytes(String asset)
			{
			using (var buffer = new MemoryStream())
			using (var source = GetAssetStream(asset))
				{
				source.CopyTo(buffer);
				return buffer.ToArray();
				}
			}

		public static Stream GetAssetStream(String asset)
			{
#if ANDROID
			var woof = Android.App.Application.Context.Assets.List("Content/Levels");
			return Android.App.Application.Context.Assets.Open(asset);
#else
			return File.OpenRead(asset);
#endif
			}
		}
	}
