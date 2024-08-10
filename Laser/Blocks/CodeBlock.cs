using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal abstract class CodeBlock
		{
		public LaserGame Game { get; }

		public Boolean IsStarted { get; private set; }
		public Boolean IsFinished { get; private set; }

		/// <summary>
		/// Code block was launched as the first block in a new child queue.
		/// </summary>
		protected Boolean IsChild { get; private set; }

		private ICodeBlockScheduler _Scheduler;

		public CodeBlock(LaserGame game)
			{
			Game = game;
			}

		public override String ToString() => GetType().Name.Replace("CodeBlock", String.Empty);

		public virtual CodeBlockMouseMode MouseMode => CodeBlockMouseMode.SystemCursor;

		internal void Start(ICodeBlockScheduler scheduler, Boolean isChild)
			{
			if (IsStarted)
				return;

			_Scheduler = scheduler;
			IsChild = isChild;

			OnStart();

			IsStarted = true;
			}

		internal void Stop()
			{
			if (!IsStarted)
				return;

			OnStop();

			IsStarted = false;
			}

		protected internal virtual void OnStart()
			{
			}

		protected internal virtual void OnStop()
			{
			}

		protected void ScheduleChild(CodeBlock child, TransitionFactory transitionIn = null, TransitionFactory transitionOut = null)
			{
			if (child == null)
				return;

			_Scheduler.ScheduleChild(child, transitionIn, transitionOut);
			}

		/// <summary>
		/// Finish the current code block. Optionally enqueue another code block to follow.
		/// </summary>
		/// <param name="successor">Optional code block to succeed this one.</param>
		/// <param name="transition">Transition used to move from current to next code block.</param>
        protected void Finish(CodeBlock successor = null, TransitionFactory transition = null)
			{
			if (IsFinished)
				return;

			if (successor != null)
				_Scheduler.ScheduleNext(successor, transition);

			IsFinished = true;
			}

		/// <summary>
		/// Finish the current code block AND cancel any scheduled code blocks in this queue, returning to parent queue.
		/// </summary>
		/// <param name="suppressTransition">Suppress any outgoing transition for the current queue.</param>
		protected void FinishQueue(Boolean suppressTransition = false)
			{
			if (IsFinished)
				return;

			_Scheduler.RemoveAll(suppressTransition);
			IsFinished = true;
			}

		internal abstract void Update(GameTime gameTime);

		internal abstract void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime);
		}
	}
