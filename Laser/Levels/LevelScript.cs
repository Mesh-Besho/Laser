using System;
using System.IO;
using System.Linq;

namespace Laser.Levels
	{
	internal class LevelScript
		{
		public Boolean IsStrictClassicMode { get; set; }
		public LevelInstruction[] Instructions { get; }

		public LevelScript(Stream stream, Boolean isStrictClassicMode)
			: this(isStrictClassicMode)
			{
			using (var reader = new StreamReader(stream))
				{
				var Lines = reader.ReadToEnd().Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
				Instructions = ParseAll(Lines);
				}
			}

		public LevelScript(String scriptPath, Boolean isStrictClassicMode)
			: this(isStrictClassicMode)
			{
			var Lines = File.ReadAllLines(scriptPath);
			Instructions = ParseAll(Lines);
			}

		private LevelScript(Boolean isStrictClassicMode)
			{
			IsStrictClassicMode = isStrictClassicMode;
			}

		private LevelInstruction[] ParseAll(String[] lines)
			{
			return lines
				.Select(ParseInstruction)
				.Where(l => l != null)
				.ToArray();
			}

		private LevelInstruction ParseInstruction(String line)
			{
			if (line.StartsWith('!'))
				return null;

			// Original level files contained many errors, and the original game simply ignored these lines completely.
			// In the updated level files, all incorrect lines are fixed but prefixed with '>'. If we are in strict classic
			// mode, ignore those lines as they would have originally been, otherwise include them as was actually intended.
			// Lines can also begin with '<' which means they should *only* be read in classic mode. Combining the two,
			// we are able to make other kinds of corrections and improvements such as fixing spelling mistakes.

			if (line.StartsWith('>'))
				{
				if (IsStrictClassicMode)
					return null;

				// Strip the prefix and parse as normal
				line = line.Substring(1);
				}

			else if (line.StartsWith('<'))
				{
				if (!IsStrictClassicMode)
					return null;

				// Strip the prefix and parse as normal
				line = line.Substring(1);
				}

			// Also allow some changes depending on mobile or desktop.

			else if (line.StartsWith("@Mobile:", StringComparison.OrdinalIgnoreCase))
				{
#if !ANDROID
				return null;
#else
				// Strip the prefix and parse as normal
				line = line.Substring("@Mobile:".Length);
#endif
				}

			else if (line.StartsWith("@Desktop:", StringComparison.OrdinalIgnoreCase))
				{
#if ANDROID
				return null;
#else
				// Strip the prefix and parse as normal
				line = line.Substring("@Desktop:".Length);
#endif
				}

			// Parse the line:

			var Bits = line
				.ToUpper()
				.Split(',')
				.Select(p => p.Trim())
				.ToArray();

			if (Bits[0] == "SECTION" || Bits[0] == "ENDSECTION") // No idea what this does, is only found in L0
				return null;

			if (Bits[0] == "END") // Every level file ends with 'END,0'. Parameter appears to be unused
				return null;

			if (Bits[0] == MoveLevelInstruction.CommandString)
				return ParseMoveInstruction(Bits);

			if (Bits[0] == PauseLevelInstruction.CommandString)
				return ParsePauseInstruction(Bits);

			if (Bits[0] == WriteLevelInstruction.CommandString)
				return ParseWriteInstruction(Bits);

			if (Bits[0] == NewTargetLevelInstruction.CommandString)
				return ParseNewTargetInstruction(Bits);

			if (Bits[0] == NewLaserLevelInstruction.CommandString)
				return ParseNewLaserInstruction(Bits);

			throw new Exception($"Unknown level script command '{Bits[0]}'");
			}

		private MoveLevelInstruction ParseMoveInstruction(String[] bits)
			{
			if (bits.Length != 2)
				throw new Exception($"{MoveLevelInstruction.CommandString} command expects 1 parameter");

			if (!Int32.TryParse(bits[1], out var param1) || param1 < 0 || param1 > 4)
				throw new Exception($"{MoveLevelInstruction.CommandString} command parameter 1 should be integer from 0 to 4, representing direction");

			return new MoveLevelInstruction((MovementDirection)param1);
			}

		private PauseLevelInstruction ParsePauseInstruction(String[] bits)
			{
			if (bits.Length != 2)
				throw new Exception($"{PauseLevelInstruction.CommandString} command expects 1 parameter");

			if (!Int32.TryParse(bits[1], out var param1) || param1 < 1 || param1 > 1000)
				throw new Exception($"{PauseLevelInstruction.CommandString} command parameter 1 should be integer from 1 to 1000, representing units to pause reading for");

			return new PauseLevelInstruction(param1);
			}

		private WriteLevelInstruction ParseWriteInstruction(String[] bits)
			{
			if (bits.Length != 4)
				throw new Exception($"{WriteLevelInstruction.CommandString} command expects 3 parameters");

			if (!Int32.TryParse(bits[1], out var param1) || param1 < 1 || param1 > 1000)
				throw new Exception($"{WriteLevelInstruction.CommandString} command parameter 1 should be integer from 1 to 1000, representing units duration for text to be displayed");

			var param2 = bits[2].Replace('_', ' ');

			if (!Int32.TryParse(bits[3], out var param3) || param3 < 0 || param3 > 15)
				throw new Exception($"{WriteLevelInstruction.CommandString} command parameter 3 should be integer from 0 to 15, representing CGA colour code for text");

			return new WriteLevelInstruction(param1, param2, param3);
			}

		private NewTargetLevelInstruction ParseNewTargetInstruction(String[] bits)
			{
			var MaxHp = IsStrictClassicMode ? 255 : 15;

			if (bits.Length != 4)
				throw new Exception($"{NewTargetLevelInstruction.CommandString} command expects 3 parameters");

			if (!Int32.TryParse(bits[1], out var param1) || param1 < 0 || param1 > 319)
				throw new Exception($"{NewTargetLevelInstruction.CommandString} command parameter 1 should be integer from 0 to 319, representing pixel offset along moving edge");

			if (!Int32.TryParse(bits[2], out var param2) || param2 < 0 || param2 > 3)
				throw new Exception($"{NewTargetLevelInstruction.CommandString} command parameter 2 should be integer from 0 to 3, representing target type");

			if (!Int32.TryParse(bits[3], out var param3) || param3 < 0 || param3 > MaxHp)
				throw new Exception($"{NewTargetLevelInstruction.CommandString} command parameter 3 should be integer from 0 to {MaxHp}, representing target hit points");

			return new NewTargetLevelInstruction(param1, (TargetType)param2, param3);
			}

		private NewLaserLevelInstruction ParseNewLaserInstruction(String[] bits)
			{
			if (bits.Length != 3)
				throw new Exception($"{NewLaserLevelInstruction.CommandString} command expects 2 parameters");

			if (!Int32.TryParse(bits[1], out var param1) || param1 < 0 || param1 > 319)
				throw new Exception($"{NewLaserLevelInstruction.CommandString} command parameter 1 should be integer from 0 to 319, representing pixel offset along moving edge");

			if (!Int32.TryParse(bits[2], out var param2) || param2 < 0 || param2 > 3)
				throw new Exception($"{NewLaserLevelInstruction.CommandString} command parameter 2 should be integer from 1 to 3, representing laser type");

			return new NewLaserLevelInstruction(param1, (LaserType)param2);
			}
		}
	}