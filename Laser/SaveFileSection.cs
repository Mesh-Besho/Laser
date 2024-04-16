using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Laser
	{
	public class SaveFileSection
		{
		private readonly Dictionary<String, Byte[]> _Data = new Dictionary<String, Byte[]>();

		public Guid Type { get; private set; }
		public String Name { get; private set; }

		public String[] Keys => _Data.Keys.ToArray();

		public SaveFileSection(Guid type, String name = null)
			{
			Type = type;
			Name = name ?? String.Empty;
			}

		public SaveFileSection(Byte[] data)
			{
			using (var reader = new BinaryReader(new MemoryStream(data), Encoding.UTF8))
				Read(reader);
			}

		protected void Read(BinaryReader reader)
			{
			Name = reader.ReadString();
			Type = new Guid(reader.ReadBytes(16));

			var Count = reader.ReadUInt16();

			for (var index = 0; index < Count; index++)
				{
				var Key = reader.ReadString();
				var ValueLength = reader.ReadUInt16();
				var Value = reader.ReadBytes(ValueLength);

				_Data.Add(Key, Value);
				}
			}

		private Byte[] Write()
			{
			using (var buffer = new MemoryStream())
			using (var writer = new BinaryWriter(buffer, Encoding.UTF8))
				{
				Write(writer);
				return buffer.ToArray();
				}
			}

		protected void Write(BinaryWriter writer)
			{
			writer.Write(Name);
			writer.Write(Type.ToByteArray());

			writer.Write((UInt16)_Data.Count);

			foreach (var kvp in _Data)
				{
				writer.Write(kvp.Key);
				writer.Write((UInt16)kvp.Value.Length);
				writer.Write(kvp.Value);
				}
			}

		internal static CorruptSaveException CreateCorruptException(String key) => new CorruptSaveException($"Corrupt save file, key '{key}'");

		public SaveFileSection GetSection(String key) => TryGetSection(key, out var value) ? value : throw CreateCorruptException(key);

		public Boolean TryGetSection(String key, out SaveFileSection value) => TryGet(key, out value, v => new SaveFileSection(v));

		public SaveFileSection[] GetSectionArray(String key) => TryGetSectionArray(key, out var value) ? value : throw CreateCorruptException(key);

		public Boolean TryGetSectionArray(String key, out SaveFileSection[] value) => TryGetArray(key, out value, null, v => new SaveFileSection(v));

		public Boolean GetBoolean(String key) => TryGetBoolean(key, out var value) ? value : throw CreateCorruptException(key);

		public Boolean TryGetBoolean(String key, out Boolean value) => TryGet(key, out value, v => BitConverter.ToBoolean(v));

		public Byte GetByte(String key) => TryGetByte(key, out var value) ? value : throw CreateCorruptException(key);

		public Boolean TryGetByte(String key, out Byte value) => TryGet(key, out value, v => v[0]);

		public UInt16 GetUInt16(String key) => TryGetUInt16(key, out var value) ? value : throw CreateCorruptException(key);

		public Boolean TryGetUInt16(String key, out UInt16 value) => TryGet(key, out value, v => BitConverter.ToUInt16(v, 0));

		public Int16 GetInt16(String key) => TryGetInt16(key, out var value) ? value : throw CreateCorruptException(key);

		public Boolean TryGetInt16(String key, out Int16 value) => TryGet(key, out value, v => BitConverter.ToInt16(v, 0));

		public UInt32 GetUInt32(String key) => TryGetUInt32(key, out var value) ? value : throw CreateCorruptException(key);

		public Boolean TryGetUInt32(String key, out UInt32 value) => TryGet(key, out value, v => BitConverter.ToUInt32(v, 0));

		public Int32 GetInt32(String key) => TryGetInt32(key, out var value) ? value : throw CreateCorruptException(key);

		public Boolean TryGetInt32(String key, out Int32 value) => TryGet(key, out value, v => BitConverter.ToInt32(v, 0));

		public UInt64 GetUInt64(String key) => TryGetUInt64(key, out var value) ? value : throw CreateCorruptException(key);

		public Boolean TryGetUInt64(String key, out UInt64 value) => TryGet(key, out value, v => BitConverter.ToUInt64(v, 0));

		public Int64 GetInt64(String key) => TryGetInt64(key, out var value) ? value : throw CreateCorruptException(key);

		public Boolean TryGetInt64(String key, out Int64 value) => TryGet(key, out value, v => BitConverter.ToInt64(v, 0));

		public Single GetSingle(String key) => TryGetSingle(key, out var value) ? value : throw CreateCorruptException(key);

		public Boolean TryGetSingle(String key, out Single value) => TryGet(key, out value, v => BitConverter.ToSingle(v, 0));

		public Double GetDouble(String key) => TryGetDouble(key, out var value) ? value : throw CreateCorruptException(key);

		public Boolean TryGetDouble(String key, out Double value) => TryGet(key, out value, v => BitConverter.ToDouble(v, 0));

		public String GetString(String key) => TryGetString(key, out var value) ? value : throw CreateCorruptException(key);

		public Boolean TryGetString(String key, out String value) => TryGet(key, out value, v => Encoding.UTF8.GetString(v));

		private Boolean TryGet<T>(String key, out T value, Func<Byte[], T> converter)
			{
			if (_Data.TryGetValue(key, out var rawValue))
				{
				value = converter(rawValue);
				return true;
				}

			value = default;
			return false;
			}

		private Boolean TryGetArray<T>(String key, out T[] value, Int32? elementLength, Func<Byte[], T> converter)
			{
			if (_Data.TryGetValue(key, out var rawValue))
				{
				using (var reader = new BinaryReader(new MemoryStream(rawValue)))
					{
					var Length = reader.ReadUInt16();
					value = new T[Length];

					for (var index = 0; index < Length; index++)
						{
						var ElementLength = elementLength ?? reader.ReadUInt16();
						var ElementBytes = reader.ReadBytes(ElementLength);

						value[index] = converter(ElementBytes);
						}
					}

				return true;
				}

			value = default;
			return false;
			}

		public void SetSection(String key, SaveFileSection value)
			{
			using (var stream = new MemoryStream())
				{
				using (var writer = new BinaryWriter(stream, Encoding.UTF8))
					value.Write(writer);

				_Data[key] = stream.ToArray();
				}
			}

		public void SetSectionArray(String key, SaveFileSection[] value)
			{
			using (var stream = new MemoryStream())
				{
				using (var writer = new BinaryWriter(stream, Encoding.UTF8))
					{
					writer.Write((UInt16)value.Length);

					foreach (var valueItem in value)
						{
						var valueBytes = valueItem.Write();
						writer.Write((UInt16)valueBytes.Length);
						writer.Write(valueBytes);
						}
					}

				_Data[key] = stream.ToArray();
				}
			}

		internal void SetBoolean(String key, Boolean value) => _Data[key] = BitConverter.GetBytes(value);

		internal void SetByte(String key, Byte value) => _Data[key] = [value];

		internal void SetUInt16(String key, UInt16 value) => _Data[key] = BitConverter.GetBytes(value);

		internal void SetInt16(String key, UInt16 value) => _Data[key] = BitConverter.GetBytes(value);

		internal void SetUInt32(String key, UInt32 value) => _Data[key] = BitConverter.GetBytes(value);

		internal void SetInt32(String key, Int32 value) => _Data[key] = BitConverter.GetBytes(value);

		internal void SetUInt64(String key, UInt64 value) => _Data[key] = BitConverter.GetBytes(value);

		internal void SetInt64(String key, Int64 value) => _Data[key] = BitConverter.GetBytes(value);

		internal void SetSingle(String key, Single value) => _Data[key] = BitConverter.GetBytes(value);

		internal void SetDouble(String key, Double value) => _Data[key] = BitConverter.GetBytes(value);

		internal void SetString(String key, String value) => _Data[key] = Encoding.UTF8.GetBytes(value);
		}

	public static class SaveFileExtensions
		{
		public static Color GetColor(this SaveFileSection data, String key) => TryGetColor(data, key, out var value) ? value : throw SaveFileSection.CreateCorruptException(key);

		public static Boolean TryGetColor(this SaveFileSection data, String key, out Color value)
			{
			if (!data.TryGetUInt32(key, out var valueData))
				{
				value = default;
				return false;
				}

			value = new Color(valueData);
			return true;
			}

		public static void SetColor(this SaveFileSection data, String key, Color value) => data.SetUInt32(key, value.PackedValue);

		public static Vector2 GetVector2(this SaveFileSection data, String key) => TryGetVector2(data, key, out var value) ? value : throw SaveFileSection.CreateCorruptException(key);

		public static Boolean TryGetVector2(this SaveFileSection data, String key, out Vector2 value)
			{
			if (!data.TryGetSingle(key + ":X", out var xData) || !data.TryGetSingle(key + ":Y", out var yData))
				{
				value = default;
				return false;
				}

			value = new Vector2(xData, yData);
			return true;
			}

		public static void SetVector2(this SaveFileSection data, String key, Vector2 value)
			{
			data.SetSingle(key + ":X", value.X);
			data.SetSingle(key + ":Y", value.Y);
			}
		}
	}