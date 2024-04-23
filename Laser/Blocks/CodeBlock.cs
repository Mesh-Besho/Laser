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

		private ICodeBlockScheduler _Scheduler;

		public CodeBlock(LaserGame game)
			{
			Game = game;
			}

		public override String ToString() => GetType().Name.Replace("CodeBlock", String.Empty);

		public virtual CodeBlockMouseMode MouseMode => CodeBlockMouseMode.SystemCursor;

		internal void Start(ICodeBlockScheduler scheduler)
			{
			if (IsStarted)
				return;

			_Scheduler = scheduler;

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

		protected void ScheduleChild(CodeBlock child, TransitionFactory transition = null)
			{
			if (child == null)
				return;

			_Scheduler.ScheduleBlock(CodeBlockScheduleMode.Child, child, transition);
			}

        protected void Finish(CodeBlock successor = null)
			{
			if (IsFinished)
				return;

			if (successor != null)
				_Scheduler.ScheduleBlock(CodeBlockScheduleMode.Next, successor);

			IsFinished = true;
			}

        internal abstract void Update(GameTime gameTime);

		internal abstract void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime);
		}
	}
