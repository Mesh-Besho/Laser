using System;
using System.Collections.Generic;

namespace Laser
	{
	public class MusicSong
		{
		public String Title { get; }
		public String Artist { get; }
		public IDictionary<String, MusicFile> Files { get; }
		public IDictionary<String, MusicSection> Sections { get; }
		public IList<MusicSchedulePart> Schedule { get; }

		public MusicSong(String title = "Untitled", String artist = "Unknown")
			{
			Title = title;
			Artist = artist;
			Files = new Dictionary<String, MusicFile>();
			Sections = new Dictionary<String, MusicSection>();
			Schedule = new List<MusicSchedulePart>();
			}
		}
	}
