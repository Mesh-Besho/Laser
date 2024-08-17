using System;
using System.Text.Json;

namespace Laser
	{
	public class MusicManager
		{
		public LaserGame Game { get; }

		public MusicPlayer CurrentPlayer { get; private set; }

		public MusicManager(LaserGame game)
			{
			Game = game;
			}

		public MusicSong Load(String name)
			{
			using (var input = Platform.GetAssetStream("Content/Music/" + name + ".mi"))
				{
				var Data = JsonSerializer.Deserialize<JsonElement>(input);
				return Load(Data);
				}
			}

		private MusicSong Load(JsonElement data)
			{
			var SongTitle = data.TryGetProperty("title", out var titleProperty) ? titleProperty.GetString() : null;
			var SongArtist = data.TryGetProperty("artist", out var artistProperty) ? artistProperty.GetString() : null;

			var Song = new MusicSong(SongTitle, SongArtist);

			var FilesProperty = data.GetProperty("files");

			foreach (var fileNode in FilesProperty.EnumerateArray())
				{
				var FileName = fileNode.GetProperty("name").GetString();
				var FileFile = fileNode.GetProperty("file").GetString();

				var File = LoadFile(FileName, FileFile);
				Song.Files.Add(FileName, File);
				}

			var SectionsProperty = data.GetProperty("sections");

			foreach (var sectionNode in SectionsProperty.EnumerateArray())
				{
				var SectionName = sectionNode.GetProperty("name").GetString();
				var SectionFile = sectionNode.GetProperty("file").GetString();
				var SectionStart = sectionNode.GetProperty("start").GetDouble();
				var SectionEnd = sectionNode.GetProperty("end").GetDouble();

				var Section = new MusicSection
					{
					Name = SectionName,
					File = Song.Files[SectionFile],
					Start = SectionStart,
					End = SectionEnd
					};

				if (Section.End == 0)
					Section.End = Section.File.Length;


				Song.Sections.Add(SectionName, Section);
				}

			var ScheduleProperty = data.GetProperty("schedule");

			foreach (var scheduleNode in ScheduleProperty.EnumerateArray())
				{
				var ScheduleSection = scheduleNode.GetProperty("section").GetString();
				var ScheduleLoop = scheduleNode.GetProperty("loop").GetInt32();

				var Part = new MusicSchedulePart
					{
					Section = Song.Sections[ScheduleSection],
					Loop = ScheduleLoop
					};
				Song.Schedule.Add(Part);
				}

			return Song;
			}

		private MusicFile LoadFile(String name, String file)
			{
			// Require random access, because we seek for looping
			var File = Platform.GetAssetStream($"Content/Music/{file}", randomAccess: true);

			return new MusicFile(name, File);
			}

		public MusicPlayer Play(MusicSong song)
			{
			Stop();

			if (song == null)
				return null;

			CurrentPlayer = new MusicPlayer(this, song);
			CurrentPlayer.Play(1000);
			return CurrentPlayer;
			}

		public void Stop()
			{
			CurrentPlayer?.Stop();
			CurrentPlayer = null;
			}

		internal void Update(Microsoft.Xna.Framework.GameTime gameTime)
			{
			CurrentPlayer?.Update(gameTime);
			}
		}
	}
