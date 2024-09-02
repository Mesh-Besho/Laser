using Android.App;
using Android.Content.PM;
using MeshBesho.MonoQB;

namespace Laser.App.Android
	{
	[Activity(
		Label = "@string/app_name",
		MainLauncher = true,
		Icon = "@drawable/icon",
		AlwaysRetainTaskState = true,
		LaunchMode = LaunchMode.SingleInstance,
		ScreenOrientation = ScreenOrientation.SensorLandscape,
		ConfigurationChanges = ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden,
		Immersive = true
	)]
	public class MainActivity : MqbActivity
		{
		protected override MqbGame OnCreateGame()
			{
			return new LaserGame();
			}
		}
	}
