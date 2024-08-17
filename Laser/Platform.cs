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

		/// <summary>
		/// Opens a content file as a stream in a platform independent way.
		/// </summary>
		/// <param name="asset">Name of the file to open, relative to the application root.</param>
		/// <param name="randomAccess">Flag indicating whether random access is required. If false, stream can be optimized for forward-only access.</param>
		/// <returns>Open stream to the content file. Caller should dispose when finished.</returns>
		public static Stream GetAssetStream(String asset, Boolean randomAccess = false)
			{
#if ANDROID
			// Android doesn't allow seeking of the asset stream by default, and passing 'Android.Content.Res.Access.Random' to Open() doesn't seem to 
			// help, so if random access is required we'll need to buffer the whole file unfortunately. Callers should only be setting this flag when it's
			// absolutely necessary.

			if (randomAccess)
				{
				MemoryStream Buffer;

				using (var info = Android.App.Application.Context.Assets.OpenFd(asset))
					Buffer = new MemoryStream((Int32)info.Length);

				using (var source = GetAssetStream(asset, false))
					source.CopyTo(Buffer);

				Buffer.Position = 0;
				return Buffer;
				}

			// Otherwise return as normal for forward access.
			return Android.App.Application.Context.Assets.Open(asset);
#else
			// No known issues on other platforms, as files are really on the file system.
			return File.OpenRead(asset);
#endif
			}
		}
	}
