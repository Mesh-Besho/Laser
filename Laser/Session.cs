using System;
using MeshBesho.MonoQB.Storage.Save;

namespace Laser
	{
	/// <summary>
	/// Represents a session of playing LASER. Encapsulates all state needed to save and load a game.
	/// </summary>
	internal class Session
		{
		public static readonly Guid TypeId = Guid.Parse("5959F1A7-C70E-4F43-BEC6-75816E8CA741");

		internal static Session CreateDefault(LaserGame game)
			{
			return new Session(game);
			}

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

		public static Session LoadState(LaserGame game, SaveFileSection data)
			{
			var Result = new Session(game);
			Result.LoadState(data);
			return Result;
			}

		public void LoadState(SaveFileSection data)
			{
			LevelNumber = data.GetInt16("L#");

			var PlayerCount = data.GetUInt16("P#");
			Players = new SessionPlayer[PlayerCount];

			for (var playerIndex = 0; playerIndex < PlayerCount; playerIndex++)
				{
				var PlayerData = data.GetSection("P" + playerIndex);
				Players[playerIndex] = SessionPlayer.LoadState(this, PlayerData);
				}
			}

		public SaveFileSection SaveState()
			{
			var Data = new SaveFileSection(TypeId);

			Data.SetUInt16("L#", (UInt16)LevelNumber);
			Data.SetUInt16("P#", (UInt16)Players.Length);

			for (var playerIndex = 0; playerIndex < Players.Length; playerIndex++)
				Data.SetSection("P" + playerIndex, Players[playerIndex].SaveState());

			return Data;
			}
		}
	}
