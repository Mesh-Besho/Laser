using System;
using MeshBesho.MonoQB.Storage.Save;
using Laser.Levels;

namespace Laser
	{
	internal class LevelScriptReader
		{
		public static readonly Guid TypeId = Guid.Parse("C7AE1005-461E-43B5-9A5A-7716071F861A");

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

		internal void LoadState(SaveFileSection data)
			{
			Position = data.GetInt32("P");
			_HoldFrames = data.GetInt32("H");
			}

		internal SaveFileSection SaveState()
			{
			var Data = new SaveFileSection(TypeId);

			Data.SetInt32("P", Position);
			Data.SetInt32("H", _HoldFrames);

			return Data;
			}
		}
	}
