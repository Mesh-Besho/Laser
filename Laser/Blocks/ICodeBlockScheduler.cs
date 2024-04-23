namespace Laser
	{
	internal interface ICodeBlockScheduler
		{
		void ScheduleBlock(CodeBlockScheduleMode mode, CodeBlock codeBlock, TransitionFactory transition = null);
		}
	}
