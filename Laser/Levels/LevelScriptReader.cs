using Laser.Levels;
using System;

namespace Laser
	{
	internal class LevelScriptReader
		{
		public LevelScript Script { get; }
		public Int32 Position { get; private set; }

		private Int32 _HoldFrames;

		public LevelScriptReader(LevelScript script)
			{
			Script = script;
			}

		internal Boolean Advance(out LevelInstruction instruction)
			{
			instruction = default;

			if (_HoldFrames-- > 0)
				return true;

			if (Position >= Script.Instructions.Length)
				return false;

			var Next = Script.Instructions[Position++];

			if (Next is PauseLevelInstruction pause)
				_HoldFrames = pause.Units;

			else
				instruction = Next;

			return true;
			}
		}
	}