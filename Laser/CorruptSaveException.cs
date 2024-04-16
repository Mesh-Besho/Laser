using System;
using System.Runtime.Serialization;

namespace Laser
	{
	[Serializable]
	public class CorruptSaveException : Exception
		{
		public CorruptSaveException()
			{
			}

		public CorruptSaveException(String message) : base(message)
			{
			}

		public CorruptSaveException(String message, Exception innerException) : base(message, innerException)
			{
			}

		protected CorruptSaveException(SerializationInfo info, StreamingContext context) : base(info, context)
			{
			}
		}
	}