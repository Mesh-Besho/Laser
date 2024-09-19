namespace DqbReader
	{
	/// <summary>
	/// An 18-bit color (6 bits each for red, green and blue).
	/// </summary>
	/// <remarks>
	/// This structure is used to accurately represent the colors as used by VGA mode 13h. It is not designed to be useful 
	/// in an actual game - you will likely want to immediately convert these colors to another type better suited to the 
	/// graphics library you are working with.
	/// </remarks>
	public struct Rgb18
		{
        public Rgb18(Byte r, Byte g, Byte b)
        {
			if (r > 63)
				throw new ArgumentOutOfRangeException(nameof(r), "Red component must be in range 0-63");

			if (g > 63)
				throw new ArgumentOutOfRangeException(nameof(g), "Green component must be in range 0-63");

			if (b > 63)
				throw new ArgumentOutOfRangeException(nameof(b), "Blue component must be in range 0-63");

			R = r;
			G = g;
			B = b;
			}

        public Byte R { get; }
		public Byte G { get; }
		public Byte B { get; }
		}
	}
