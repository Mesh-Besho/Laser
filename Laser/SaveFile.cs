using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace Laser
	{
	public class SaveFile : IDisposable
		{
		private FileStream _Stream;
		private BinaryWriter _Writer;
		private BinaryReader _Reader;

		public SaveFile(String filename, FileAccess access)
			{
			if (access == FileAccess.Read)
				{
				_Stream = File.OpenRead(filename);
				_Reader = new BinaryReader(_Stream);
				}

			else if (access == FileAccess.Write)
				{
				_Stream = File.Create(filename);
				_Writer = new BinaryWriter(_Stream);
				}

			else
				throw new ArgumentOutOfRangeException(nameof(access));
			}

		public Byte ReadByte() => (Byte)_Stream.ReadByte();

		public Boolean ReadBoolean() => ReadByte() > 0;

		public UInt16 ReadUInt16() => _Reader.ReadUInt16();

		public Int32 ReadInt32() => _Reader.ReadInt32();

		public Dictionary<TKey, TValue> ReadDictionary<TKey, TValue>()
			{
			var Count = ReadUInt16();
			var Value = new Dictionary<TKey, TValue>(Count);

			for (var index = 0; index < Count; index++)
				{
				var PairKey = (TKey)ReadValue(typeof(TKey));
				var PairValue = (TValue)ReadValue(typeof(TValue));
				Value.Add(PairKey, PairValue);
				}

			return Value;
			}

		public Object ReadValue(Type type)
			{
			if (type == typeof(Byte))
				return ReadByte();

			else if (type == typeof(UInt16))
				return ReadUInt16();

			else
				throw new ArgumentOutOfRangeException($"Type {type.Name} not supported");
			}

		public void WriteByte(Byte value) => _Stream.WriteByte(value);

		public void WriteBoolean(Boolean value) => WriteByte(value ? (Byte)1 : (Byte)0);

		public void WriteUInt16(UInt16 value) => _Writer.Write(value);

		public void WriteInt32(Int32 value) => _Writer.Write(value);

		public void WriteDictionary(IDictionary value)
			{
			WriteUInt16((UInt16)value.Count);

			var Enum = value.GetEnumerator();

			while (Enum.MoveNext())
				{
				WriteValue(Enum.Key);
				WriteValue(Enum.Value);
				}
			}

		public void WriteValue(Object value)
			{
			if (value is Byte)
				WriteByte((Byte)value);

			else if (value is  UInt16) 
				WriteUInt16((UInt16)value);

			else
				throw new ArgumentOutOfRangeException($"Type {value.GetType().Name} not supported");
			}

		public void Dispose()
			{
			_Stream.Dispose();
			}
		}
	}
