using System;
using System.Collections.Generic;

namespace Laser
	{
	public class MusicSong
		{
		/// <summary>
		/// Identifying name of this song. Not the same as <see cref="Title"/>.
		/// </summary>
		public String Name { get; }

		/// <summary>
		/// Friendly title of this song, for display.
		/// </summary>
		public String Title { get; }

		/// <summary>
		/// Artist of this song, for display.
		/// </summary>
		public String Artist { get; }

		/// <summary>
		/// Attribution notice required by license, if any.
		/// </summary>
		public String Attribution { get; }

		public IDictionary<String, MusicFile> Files { get; }
		public IDictionary<String, MusicSection> Sections { get; }
		public IList<MusicSchedulePart> Schedule { get; }

		public MusicSong(String name, String title = "Untitled", String artist = "Unknown", String attribution = null)
			{
			Name = name;
			Title = title;
			Artist = artist;
			Files = new Dictionary<String, MusicFile>();
			Sections = new Dictionary<String, MusicSection>();
			Schedule = new List<MusicSchedulePart>();
			Attribution = attribution ?? String.Empty;
			}
		}
	}
