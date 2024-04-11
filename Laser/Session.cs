using System;

namespace Laser
	{
	/// <summary>
	/// Represents a session of playing LASER. Encapsulates all state needed to save and load a game.
	/// </summary>
	internal class Session
		{
		public LaserGame Game { get; }

		public Int32 LevelNumber { get; set; }

		public SessionPlayer[] Players { get; private set; }

		public SessionPlayer LocalPlayer => Players[0];

		public Session(LaserGame game)
			{
			Game = game;
			LevelNumber = game.Options.GetStartLevel();
			Players = new[] { new SessionPlayer(this) };
			}

		public static Session LoadFrom(LaserGame game, SaveFile file)
			{
			var Result = new Session(game);
			Result.Load(file);
			return Result;
			}

		public void Load(SaveFile file)
			{
			LevelNumber = file.ReadUInt16();

			var PlayerCount = file.ReadUInt16();

			Players = new SessionPlayer[PlayerCount];

			for (var playerIndex = 0; playerIndex < PlayerCount; playerIndex++)
				Players[playerIndex] = SessionPlayer.LoadFrom(this, file);
			}

		public void Save(SaveFile file)
			{
			file.WriteUInt16((UInt16)LevelNumber);

			file.WriteUInt16((UInt16)Players.Length);

			foreach (var player in Players)
				player.Save(file);
			}
		}
	}
