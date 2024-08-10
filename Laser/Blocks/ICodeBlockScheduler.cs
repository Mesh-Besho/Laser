using System;

namespace Laser
	{
	internal interface ICodeBlockScheduler
		{
		/// <summary>
		/// Schedule a code block within the current queue, with an optional transition.
		/// </summary>
		/// <param name="codeBlock">Next code block to execute.</param>
		/// <param name="transition">Transition to use.</param>
		void ScheduleNext(CodeBlock codeBlock, TransitionFactory transition = null);

		/// <summary>
		/// Schedule a code block, creating a new child queue with optional in and out transitions.
		/// </summary>
		/// <param name="codeBlock">First code block to execute in new child queue.</param>
		/// <param name="transitionIn">Incoming transition for the new queue.</param>
		/// <param name="transitionOut">Outgoing transition for the new queue.</param>
		void ScheduleChild(CodeBlock codeBlock, TransitionFactory transitionIn = null, TransitionFactory transitionOut = null);

		/// <summary>
		/// Remove all code blocks after the currently executing one from the current queue.
		/// </summary>
		/// <param name="suppressTransition">Suppress any outgoing transition for the queue.</param>
		void RemoveAll(Boolean suppressTransition);
		}
	}
