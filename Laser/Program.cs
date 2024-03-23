namespace Laser
	{
	public static class Program
		{
		public static void Main()
			{
			Platform.Initialize();

			using (var game = new LaserGame())
				game.Run();
			}
		}
	}
