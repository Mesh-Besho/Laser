namespace Laser
	{
	internal interface ICodeBlockScheduler
		{
		void ScheduleBlock(CodeBlockScheduleMode mode, params CodeBlock[] codeBlock);
		}
	}
