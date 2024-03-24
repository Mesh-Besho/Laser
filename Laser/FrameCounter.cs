using System;
using System.Collections.Generic;
using System.Linq;

namespace Laser
	{
	public class FrameCounter
		{
		public Int64 TotalFrames { get; private set; }
		public Single TotalSeconds { get; private set; }
		public Single AverageFramesPerSecond { get; private set; }
		public Single CurrentFramesPerSecond { get; private set; }

		public const Int32 MaximumSamples = 100;

		private Queue<Single> _SampleBuffer = new Queue<Single>();

		public Boolean Update(Single deltaTime)
			{
			CurrentFramesPerSecond = 1.0f / deltaTime;

			_SampleBuffer.Enqueue(CurrentFramesPerSecond);

			if (_SampleBuffer.Count > MaximumSamples)
				{
				_SampleBuffer.Dequeue();
				AverageFramesPerSecond = _SampleBuffer.Average(i => i);
				}

			else
				AverageFramesPerSecond = CurrentFramesPerSecond;

			TotalFrames++;
			TotalSeconds += deltaTime;
			return true;
			}
		}
	}