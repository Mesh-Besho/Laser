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
		private readonly Single[] _FloatBuffer;
		private readonly Byte[] _IntBuffer;

		internal MusicFile(String name, Stream file, Double bufferDuration = 0.1f)
			{
			Name = name;

			_File = new PVorbis.VorbisReader(file, true);
			_File.Initialize();

			var BufferSize = (Int32)(bufferDuration * _File.SampleRate * _File.Channels);
			BufferSize += BufferSize % 4;

			_FloatBuffer = new Single[BufferSize];
			_FloatBuffer = new Single[BufferSize];
			}

		internal ReadOnlySpan<Byte> ReadSamples(Span<Byte> buffer, Int32 requestedSamples, out Int32 readSamples)
			{
			return Read(buffer, requestedSamples, out _, out readSamples, out _);
			}

		internal ReadOnlySpan<Byte> ReadSeconds(Span<Byte> buffer, Double requestedSeconds, out Double readSeconds)
			{
			return Read(buffer, (((Int32)(requestedSeconds * _File.SampleRate) / 2) * 2), out readSeconds, out _, out _);
			}

		private ReadOnlySpan<Byte> Read(Span<Byte> buffer, Int32 requestedSamples, out Double readSeconds, out Int32 readSamples, out Int32 readBytes)
			{
			// Calculate how many samples could fit in the provided arrays
			var MaxInputSamples = _FloatBuffer.Length / _File.Channels;
			var MaxOutputSamples = (Int32)((buffer.Length / sizeof(Int16)) / _File.Channels);
			requestedSamples = Math.Min(Math.Min(requestedSamples, MaxOutputSamples), MaxInputSamples);

			readSamples = _File.ReadSamples(_FloatBuffer.AsSpan(0, requestedSamples * _File.Channels));
			readSeconds = (Double)readSamples / (Double)_File.SampleRate;

			return ConvertToInt16(_FloatBuffer, buffer, readSamples, out readBytes);
			}

		/// <summary>
		/// Converts sound data from float format used by Vorbis file to signed 16-bit integer format required by <see cref="Microsoft.Xna.Framework.Audio.DynamicSoundEffectInstance"/>.
		/// </summary>
		/// <param name="inputBuffer">Samples as array of floats, interleaved by channel.</param>
		/// <param name="sampleCount">Number of samples in the buffer.</param>
		/// <param name="byteCount">Outputs number of bytes </param>
		/// <returns></returns>
		private ReadOnlySpan<Byte> ConvertToInt16(ReadOnlySpan<Single> inputBuffer, Span<Byte> outputBuffer, Int32 sampleCount, out Int32 byteCount)
			{
			byteCount = sampleCount * sizeof(Int16) * _File.Channels;

			if (byteCount > outputBuffer.Length)
				throw new Exception("Output buffer is too small");

			// The sample buffer has the channels interleaved in the same way as we want in the wave data, so only need
			// to iterate through the whole buffer and scale the values from Single to Int16

			var TotalSampleCount = sampleCount * _File.Channels;

			for (var sampleIndex = 0; sampleIndex < TotalSampleCount; sampleIndex++)
				{
				var Sample = inputBuffer[sampleIndex];
				var woof = (Int16)(Sample >= 0f ? Sample * Int16.MaxValue : (Sample) * Int16.MinValue * -1f);
				outputBuffer[sampleIndex * 2 + 0] = (Byte)woof;
				outputBuffer[sampleIndex * 2 + 1] = (Byte)(woof >> 8);
				}

			if (outputBuffer.Length > byteCount)
				outputBuffer = outputBuffer.Slice(0, byteCount);

			return outputBuffer;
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
				// TODO: Shoule be able to read a smaller number of samples than the size of the buffer, but this overload of ReadSamples() appears to have a bug
				//       Instead, slice the array to pretend to be the size we want, samples*channels.

				// ToSkip = _File.ReadSamples(SkipBuffer, ToSkip, 0);
				ToSkip = _File.ReadSamples(new Span<Single>(SkipBuffer, 0, ToSkip * _File.Channels));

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
