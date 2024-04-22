using System;
using Android.App;
using Android.Content.PM;
using Android.Content.Res;
using Android.OS;
using Android.Views;
using Microsoft.Xna.Framework;

using aPoint = Android.Graphics.Point;
using aRect = Android.Graphics.Rect;
using aOS = Android.OS;

namespace Laser.App.Android
	{
	[Activity(
		Label = "@string/app_name",
		MainLauncher = true,
		Icon = "@drawable/icon",
		AlwaysRetainTaskState = true,
		LaunchMode = LaunchMode.SingleInstance,
		ScreenOrientation = ScreenOrientation.SensorLandscape,
		ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden | ConfigChanges.ScreenSize
	)]
	public class MainActivity : AndroidGameActivity
		{
		private Boolean _setImmersive = true;

		private LaserGame _game;
		private View _view;

		protected override void OnCreate(Bundle bundle)
			{
			base.OnCreate(bundle);

			GetDisplaySize(out int width, out int height);

			_game = new LaserGame(new Point(width, height));
			_view = _game.Services.GetService(typeof(View)) as View;

			SetContentView(_view);
			_game.Run();
			}

		private void GetDisplaySize(out int width, out int height)
			{
			var realSize = new aPoint();
			WindowManager.DefaultDisplay.GetRealSize(realSize);

			System.Console.WriteLine("Default Real Size: " + realSize);

			var rectSize = new aRect();
			WindowManager.DefaultDisplay.GetRectSize(rectSize);

			System.Console.WriteLine("Default Rect Size: " + rectSize);

			if (_setImmersive) { width = realSize.X; height = realSize.Y; }
			else { width = rectSize.Width(); height = rectSize.Height(); }
			}

		protected override void OnSaveInstanceState(Bundle outState)
			{
			base.OnSaveInstanceState(outState);
			_game?.NotifyExiting();
			}

		public override void OnConfigurationChanged(Configuration newConfig)
			{
			GetDisplaySize(out int width, out int height);
			//_game.ConfigurationChanged(width, height);

			base.OnConfigurationChanged(newConfig);
			}


		public override void OnWindowFocusChanged(bool hasFocus)
			{
			base.OnWindowFocusChanged(hasFocus);

			if (_setImmersive)
				{
				if (hasFocus)
					SetImmersive();
				}
			}

		private void SetImmersive()
			{
			if (_view != null && aOS.Build.VERSION.SdkInt >= aOS.BuildVersionCodes.Kitkat)
				{
				_view.SystemUiVisibility = (StatusBarVisibility)
				  (SystemUiFlags.LayoutStable |
				   SystemUiFlags.LayoutHideNavigation |
				   SystemUiFlags.LayoutFullscreen |
				   SystemUiFlags.HideNavigation |
				   SystemUiFlags.Fullscreen |
				   SystemUiFlags.ImmersiveSticky);
				}
			}
		}
	}
