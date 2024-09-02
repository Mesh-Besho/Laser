using MeshBesho.MonoQB;

namespace Laser.App.Desktop
	{
	public static class Program
		{
		public static void Main()
			{
			using (var game = new LaserGame())
				Platform.Run(game);
			}
		}
	}
