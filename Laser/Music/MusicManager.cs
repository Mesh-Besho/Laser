using System;
using System.Linq;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	public class MusicManager
		{
		public LaserGame Game { get; }

		public MusicPlayer CurrentPlayer { get; private set; }

		private MusicPlayer _StoppingPlayer;
		private Double _StoppingSeconds;

		private Single _Volume;

		public MusicManager(LaserGame game)
			{
			Game = game;
			_Volume = Game.Options.SoundVolumeMusic;
			}

		public Single Volume
			{
			get => _Volume;
			set
				{
				_Volume = Math.Clamp(value, 0f, 1f);
				SetVolume();
				}
			}

		private void SetVolume()
			{
			if (CurrentPlayer != null)
				CurrentPlayer.Volume = Volume;

			if (_StoppingPlayer != null)
				_StoppingPlayer.Volume = Volume;
			}

		public MusicSong Load(String name)
			{
			using (var input = Platform.GetAssetStream("Content/Music/" + name + ".mi"))
				{
				var Data = JsonSerializer.Deserialize<JsonElement>(input);
				return Load(name, Data);
				}
			}

		private MusicSong Load(String name, JsonElement data)
			{
			var SongTitle = data.TryGetProperty("title", out var titleProperty) ? titleProperty.GetString() : null;
			var SongArtist = data.TryGetProperty("artist", out var artistProperty) ? artistProperty.GetString() : null;
			var SongCreditUrl = data.TryGetProperty("creditUrl", out var creditUrlProperty) ? creditUrlProperty.GetString() : null;

			var Song = new MusicSong(name, title: SongTitle, artist: SongArtist, attribution: SongCreditUrl);

			var FilesProperty = data.GetProperty("files");

			foreach (var fileNode in FilesProperty.EnumerateArray())
				{
				var FileName = fileNode.GetProperty("name").GetString();
				var FileFile = fileNode.GetProperty("file").GetString().Replace("{File}", name);

				var File = LoadFile(FileName, FileFile);
				Song.Files.Add(FileName, File);
				}

			if (data.TryGetProperty("sections", out var sectionsProperty))
				{
				foreach (var sectionNode in sectionsProperty.EnumerateArray())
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
				}

			else
				{
				var DefaultFile = Song.Files.ToArray()[0].Value;
				var DefaultSection = new MusicSection { Name = "all", Start = 0, End = DefaultFile.Length, File = DefaultFile };
				Song.Sections.Add(DefaultSection.Name, DefaultSection);
				}

			if (data.TryGetProperty("schedule", out var ScheduleProperty))
				{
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
				}

			else
				{
				var DefaultSection = Song.Sections.ToArray()[0].Value;
				var DefaultSchedulePart = new MusicSchedulePart { Section = DefaultSection, Loop = 0 };
				Song.Schedule.Add(DefaultSchedulePart);
				}

			return Song;
			}

		private MusicFile LoadFile(String name, String file)
			{
			// Require random access, because we seek for looping
			var File = Platform.GetAssetStream($"Content/Music/{file}", randomAccess: true);

			return new MusicFile(name, File);
			}

		public MusicPlayer Play(String name, Int32 crossfadeDuration = 0)
			{
			if (CurrentPlayer?.Song.Name == name)
				return CurrentPlayer;

			var Song = Load(name);

			if (Song == null)
				return null;

			return Play(Song, crossfadeDuration);
			}

		public MusicPlayer Play(MusicSong song, Int32 crossfadeDuration = 0)
			{
			if (CurrentPlayer?.Song == song)
				return CurrentPlayer;

			Stop(crossfadeDuration);

			if (song == null)
				return null;

			if (Game.Options.SoundShowMusicCredits)
				SetDisplayText(song);

			CurrentPlayer = new MusicPlayer(this, song) { Volume = Volume };
			CurrentPlayer.Play(crossfadeDuration);
			return CurrentPlayer;
			}

		public void Stop(Int32 fadeOutDuration = 0)
			{
			// If there's nothing to stop, do nothing
			if (CurrentPlayer == null)
				return;

			// If there's already another song 'stopping', kill it now
			if (_StoppingPlayer != null)
				KillPlayer(ref _StoppingPlayer);

			// Move current player to stopping player
			_StoppingPlayer = CurrentPlayer;
			CurrentPlayer = null;

			// If fade out requeted, start the fade and leave now
			if (fadeOutDuration > 0)
				{
				_StoppingSeconds = fadeOutDuration / 1000f;
				_StoppingPlayer.FadeOut(fadeOutDuration);
				return;
				}

			// Otherwise kill the stopping player now
			KillPlayer(ref _StoppingPlayer);
			}

		private void KillPlayer(ref MusicPlayer player)
			{
			player.Stop();
			player.Dispose();
			player = null;
			}

		internal void Update(GameTime gameTime)
			{
			CurrentPlayer?.Update(gameTime);

			if (_StoppingPlayer != null)
				{
				_StoppingSeconds -= gameTime.ElapsedGameTime.TotalSeconds;

				if (_StoppingSeconds <= 0)
					KillPlayer(ref _StoppingPlayer);

				else
					_StoppingPlayer.Update(gameTime);
				}

			_SongDisplayTime = Math.Max(0d, _SongDisplayTime - gameTime.ElapsedGameTime.TotalSeconds);
			}

		#region Drawing

		private String _SongDisplayText;
		private Double _SongDisplayTime;
		private const Double _SongDisplayHoldDuration = 4;
		private const Double _SongDisplayTransitionDuration = 0.4d;
		private const Int32 _SongDisplayBoxPadding = 8;
		private const Int32 _SongDisplayBoxMargin = 8;

		private void SetDisplayText(MusicSong song)
			{
			SetDisplayText($"♫ {song.Title} by {song.Artist}\n{song.Attribution}".TrimEnd());
			}

		private void SetDisplayText(String text)
			{
			_SongDisplayText = text;
			_SongDisplayTime = _SongDisplayHoldDuration + (_SongDisplayTransitionDuration * 2);
			}

		internal void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
			{
			if (_SongDisplayTime <= 0)
				return;

			var Font = Game.SystemFont;
			var ScreenSize = graphicsDevice.Viewport.Bounds.Size;
			var TextSize = Font.MeasureString(_SongDisplayText);

			var BackBounds = new Rectangle(
				ScreenSize.X - 1 - (Int32)TextSize.X - (_SongDisplayBoxPadding * 2) - _SongDisplayBoxMargin,
				ScreenSize.Y - 1 - (Int32)TextSize.Y - (_SongDisplayBoxPadding * 2) - _SongDisplayBoxMargin,
				(Int32)TextSize.X + (_SongDisplayBoxPadding * 2),
				(Int32)TextSize.Y + (_SongDisplayBoxPadding * 2));

			// Apply transition
			var ElapsedTime = _SongDisplayHoldDuration + (_SongDisplayTransitionDuration * 2) - _SongDisplayTime;
			var TransitionState = MathHelper.SmoothStep(0, 1, (Single)GameHelper.CalculateInOutTransitionState(_SongDisplayTransitionDuration, _SongDisplayHoldDuration, _SongDisplayTransitionDuration, ElapsedTime));
			BackBounds.X = (Int32)(ScreenSize.X - (TransitionState * (ScreenSize.X - BackBounds.X)));

			var TextPoint = new Vector2(BackBounds.X + _SongDisplayBoxPadding, BackBounds.Y + _SongDisplayBoxPadding);
			spriteBatch.DrawRectangle(BackBounds, Color.White * 0.75f * TransitionState);
			spriteBatch.DrawString(Font, _SongDisplayText, TextPoint, Color.Black * TransitionState);
			}

		#endregion
		}
	}
