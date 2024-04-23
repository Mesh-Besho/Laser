using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Laser
	{
	public class Scoreboard
		{
		public ScoreboardEntry[] Entries { get; private set; }

		private String GetFileName() => Path.Combine(Platform.GetUserDataPath(), "Scores.dat");

		internal void Load()
			{
			try
				{
				using (var file = File.OpenRead(GetFileName()))
				using (var reader = new BinaryReader(file, Encoding.UTF8, true))
					Entries = Load(reader);
				}

			catch { Entries = CreateDefaults(); }
			}

		private ScoreboardEntry[] Load(BinaryReader reader)
			{
			var Version = reader.ReadByte();
			var Count = reader.ReadByte();

			var Output = new List<ScoreboardEntry>();

			for (var index = 0; index < Count; index++)
				{
				var Time = DateTime.FromBinary(reader.ReadInt64());
				var Name = reader.ReadString();
				var Score = reader.ReadInt64();
				var Flags = (ScoreboardEntryFlags)reader.ReadUInt16();

				Output.Add(new ScoreboardEntry(Time, Name, Score, Flags));
				}

			// Sort all and return top ten, regardless of how many were in the file.

			return Output
				.OrderByDescending(e => e.Score)
				.Take(10)
				.ToArray();
			}

		internal void Save()
			{
			try
				{
				using (var file = File.Create(GetFileName()))
				using (var writer = new BinaryWriter(file, Encoding.UTF8, true))
					Save(writer);
				}

			catch { /* Oh well */ }
			}

		private void Save(BinaryWriter writer)
			{
			// Version, to allow for future format upgrades without losing scores
			writer.Write((Byte)1);

			writer.Write((Byte)Entries.Length);

			foreach (var entry in Entries)
				{
				writer.Write(entry.Time.ToBinary());
				writer.Write(entry.Name);
				writer.Write(entry.Score);
				writer.Write((UInt16)entry.Flags);
				}
			}

		private ScoreboardEntry[] CreateDefaults()
			{
			// Last modified time of the original Scores.dat, corrected for daylight saving
			var AgesAgo = new DateTime(2001, 09, 11, 20, 32, 00, DateTimeKind.Utc);

			return
				[
				new ScoreboardEntry(AgesAgo, "Mr Nobody", 500000),
				new ScoreboardEntry(AgesAgo, "Mr Nobody", 250000),
				new ScoreboardEntry(AgesAgo, "Mr Nobody", 100000),
				new ScoreboardEntry(AgesAgo, "Mr Nobody", 75000),
				new ScoreboardEntry(AgesAgo, "Mr Nobody", 50000),
				new ScoreboardEntry(AgesAgo, "Mr Nobody", 25000),
				new ScoreboardEntry(AgesAgo, "Mr Nobody", 10000),
				new ScoreboardEntry(AgesAgo, "Mr Nobody", 7500),
				new ScoreboardEntry(AgesAgo, "Mr Nobody", 5000),
				new ScoreboardEntry(AgesAgo, "Mr Nobody", 1000),
				];
			}

		internal void SubmitScore(SessionPlayer player, String name)
			{
			Entries = Entries
				.Concat(new[] { new ScoreboardEntry(DateTime.UtcNow, name, player.Score, player.ScoreFlags) })
				.OrderByDescending(e => e.Score)
				.Take(10)
				.ToArray();
			}

		internal Boolean IsWorthyScore(Int64 score)
			{
			foreach (var entry in Entries)
				if (score > entry.Score)
					return true;

			return false;
			}
		}
	}
