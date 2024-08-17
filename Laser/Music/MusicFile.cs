extern alias VorbisPizza;

using System;
using System.Diagnostics;
using System.IO;
using PVorbis = VorbisPizza::NVorbis;

namespace Laser
	{
	public class MusicFile
		{
		public String Name { get; }
		public Double Length => _File.TotalTime.TotalSeconds;

		private readonly PVorbis.VorbisReader _File;
		private readonly Single[] _Buffer;

		internal MusicFile(String name, Stream file, Double bufferDuration = 0.05f)
			{
			Name = name;

			_File = new PVorbis.VorbisReader(file, true);
			_File.Initialize();

			var BufferSize = (Int32)(bufferDuration * _File.SampleRate * _File.Channels);
			BufferSize += BufferSize % 2;

			_Buffer = new Single[BufferSize];
			}

		internal Byte[] Read(ref Double seconds, out Int32 byteCount)
			{
			if (seconds > 5d)
				seconds = 5d;

			// Calculate number of samples, and ensure its an even number
			var Samples = (Int32)(seconds * _File.SampleRate);
			Samples += Samples % 2;

			// Constrain to buffer size
			if (Samples > _Buffer.Length)
				Samples = _Buffer.Length;

			Samples = _File.ReadSamples(_Buffer);
			seconds = (Double)Samples / (Double)_File.SampleRate;

			// At this point, Samples and seconds are both the *actual* values read, regardless of what was requested.

			return ConverToPcm2(_Buffer, Samples, out byteCount);
			}

		private Byte[] ConverToPcm2(ReadOnlySpan<Single> buf, Int32 sampleCount, out Int32 byteCount)
			{
			byteCount = sampleCount * sizeof(Int16) * _File.Channels;
			var Out = new Byte[byteCount];

			// The sample buffer has the channels interleaved in the same way as we want in the wave data, so only need
			// to iterate through the whole buffer and scale the values from Single to Int16

			var TotalSampleCount = sampleCount * _File.Channels;

			for (var sampleIndex = 0; sampleIndex < TotalSampleCount; sampleIndex++)
				{
				var Sample = buf[sampleIndex];
				var woof = (Int16)(Sample >= 0f ? Sample * Int16.MaxValue : (Sample) * Int16.MinValue * -1f);
				Out[sampleIndex * 2 + 0] = (Byte)woof;
				Out[sampleIndex * 2 + 1] = (Byte)(woof >> 8);
				}

			return Out;
			}

		/// <summary>
		/// Attempt to seek to a specific position from the start of the file.
		/// </summary>
		/// <param name="filePosition">Desired position, in seconds.</param>
		/// <param name="antiPop">Seek forward again from desired position looking for next frames where samples are near zero, to avoid popping.</param>
		/// <returns>Actual position, in seconds.</returns>
		internal Double Seek(Double filePosition, Boolean antiPop = false)
			{
			if (_File.TimePosition.TotalSeconds != filePosition)
				_File.SeekTo(TimeSpan.FromSeconds(filePosition));

			if (antiPop)
				{
				// Try to seek forward to 'quiet' samples up to 1000 samples ahead. If we fail, seek back again.
				if (!SeekQuiet(1000))
					return Seek(filePosition, false);
				}

			return _File.TimePosition.TotalSeconds;
			}

		private Boolean SeekQuiet(Int32 maxSkip)
			{
			var Skipped = 0;
			var SkipBuffer = new Single[16 * _File.Channels];

			// Start with a very small test, because the file might start with a 'quiet' sample already. Increase to a larger value if not
			var ToSkip = 2;

			while (Skipped < maxSkip)
				{
				// TODO:  Shoule be able to read a smaller number of samples than the size of the buffer, but this overload of ReadSamples() appears to have a bug
				// ToSkip = _File.ReadSamples(SkipBuffer, ToSkip, 0);
				ToSkip = _File.ReadSamples(SkipBuffer);

				Skipped += ToSkip;

				for (var sampleIndex = 0; sampleIndex < ToSkip * _File.Channels; sampleIndex++)
					{
					var Sample = SkipBuffer[sampleIndex];

					if (Sample > -0.1f && Sample < 0.1f)
						{
						Debug.WriteLine($"MusicPlayer anti-pop skipped {Skipped} samples");
						return true;
						}
					}

				ToSkip = 16;
				}

			return false;
			}
		}
	}
