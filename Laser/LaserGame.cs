using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using DqbReader.PackFiles;
using Laser.Helpers;
using Laser.Input;

namespace Laser
{
    internal class LaserGame : Game, ICodeBlockScheduler
		{
		public static readonly Random Chaos = new Random();

		private GraphicsDeviceManager _graphics;
		private SpriteBatch _SpriteBatch;
		private RenderTarget2D _Target;

		public SpriteFont SystemFont { get; private set; }
		public SpriteFont GameFont { get; private set; }
		public SpriteFont EgaFont { get; private set; }
		public SpriteFont EgaBoldFont { get; private set; }
		public SpriteFont EgaItalicFont { get; private set; }
		public SpriteFont EgaBoldItalicFont { get; private set; }
		public Texture2D Pixel { get; private set; }

		private Boolean ShowDebug { get; set; }
		private FrameCounter _FrameCounter = new FrameCounter();

		internal GameOptions Options { get; }
		internal Vector2 MousePosition { get; private set; }
		internal InputStateManager Input { get; private set; }
		private CodeBlockMouseMode _LastMouseMode;

		private Stack<Queue<QueuedCodeBlock>> _BlockQueueStack;
		private CodeBlock _CurrentBlock;
		private CodeBlock _LastBlock;
		private TransitionCodeBlock _TransitionCodeBlock;
		private Boolean _ScheduleModified;

		private class QueuedCodeBlock
			{
			public CodeBlock Code { get; set; }
			public Func<CodeBlock, CodeBlock, TransitionCodeBlock> TransitionFactory { get; set; }
			}

		public LaserGame()
			{
			Content.RootDirectory = "Content";

			_graphics = new GraphicsDeviceManager(this);
			_graphics.PreferredBackBufferWidth = 320 * 6;
			_graphics.PreferredBackBufferHeight = 200 * 6;
			//_graphics.HardwareModeSwitch = false;
			//_graphics.IsFullScreen = true;
			//_graphics.SynchronizeWithVerticalRetrace = true;
			_graphics.ApplyChanges();

			const Double DesiredFps = 30d;
			TargetElapsedTime = TimeSpan.FromMilliseconds(1000d / DesiredFps);
			IsFixedTimeStep = true;
			IsMouseVisible = true;

			Options = new GameOptions();
			Options.Load();
			}

		protected override void Initialize()
			{
			_Target = new RenderTarget2D(GraphicsDevice, 320, 200);
			_SpriteBatch = new SpriteBatch(GraphicsDevice);

			Window.Title = "LASER";
			
			var InitialBlocks = new CodeBlock[]
				{
				new BlackPauseCodeBlock(this, TimeSpan.FromSeconds(1)),
				new LogoCodeBlock(this),
				new MainMenuCodeBlock(this)
				}.Select(c => new QueuedCodeBlock { Code = c });

			_BlockQueueStack = new Stack<Queue<QueuedCodeBlock>>(new[] { new Queue<QueuedCodeBlock>(InitialBlocks) });

			base.Initialize();

			Input = new InputStateManager();
			}

		protected override void LoadContent()
			{
			SystemFont = Content.Load<SpriteFont>("SystemFont");
			GameFont = FontHelper.LoadDqbFont(GraphicsDevice, Path.Combine(Content.RootDirectory, "HiTech.fnt"));
			EgaFont = FontHelper.LoadFonFont(GraphicsDevice, Path.Combine(Content.RootDirectory, "EGA.fnt"));
			EgaBoldFont = FontHelper.LoadFonFont(GraphicsDevice, Path.Combine(Content.RootDirectory, "EGA.fnt"), bold: true);
			EgaItalicFont = FontHelper.LoadFonFont(GraphicsDevice, Path.Combine(Content.RootDirectory, "EGA.fnt"), italic: true);
			EgaBoldItalicFont = FontHelper.LoadFonFont(GraphicsDevice, Path.Combine(Content.RootDirectory, "EGA.fnt"), bold: true, italic: true);

			using (var pack = PackFile.Open(Path.Combine(Content.RootDirectory, "Laser.ldt")))
				{
				var VgaPalette = pack.Contents.OfType<PackPaletteItem>().First().GetValue();
				ColorHelper.Initialize(VgaPalette);
				}

			Pixel = new Texture2D(GraphicsDevice, 1, 1);
			Pixel.SetData(new[] { Color.White });

			DrawHelper.Initialize(Pixel);
			}

		protected override void OnActivated(Object sender, EventArgs args)
			{
			base.OnActivated(sender, args);
			UpdateMouseCapture(_CurrentBlock);
			}

		protected override void OnDeactivated(Object sender, EventArgs args)
			{
			base.OnDeactivated(sender, args);
			UpdateMouseCapture(_CurrentBlock);
			}

		private void UpdateMouseCapture(CodeBlock code)
			{
			IsMouseVisible = code == null || code.MouseMode == CodeBlockMouseMode.SystemCursor;

			if (IsActive && code != null && code.MouseMode == CodeBlockMouseMode.Captured)
				Input?.CaptureMouse(Window);

			else
				Input?.ReleaseMouse();
			}

		protected override void Update(GameTime gameTime)
			{
			_CurrentBlock = GetBlock(out var transitionFactory);

			if (_CurrentBlock == null)
				{
				Exit();
				return;
				}

			if (!ReferenceEquals(_LastBlock, _CurrentBlock) && transitionFactory != null)
				_TransitionCodeBlock = transitionFactory(_LastBlock, _CurrentBlock);

			else
				{
				if (_CurrentBlock.MouseMode != _LastMouseMode)
					{
					UpdateMouseCapture(_CurrentBlock);
					_LastMouseMode = _CurrentBlock.MouseMode;
					}
				}

			_LastBlock = _CurrentBlock;

			Input.Update(gameTime.ElapsedGameTime);

			if (IsActive)
				MousePosition = ScreenToGame(Input.MousePosition).ToVector2();

			if (_TransitionCodeBlock != null)
				{
				if (_TransitionCodeBlock.IsFinished || !ReferenceEquals(_TransitionCodeBlock.NewBlock, _CurrentBlock))
					_TransitionCodeBlock = null;

				else
					_TransitionCodeBlock.Update(gameTime);
				}

			if (_TransitionCodeBlock == null)
				_CurrentBlock.Update(gameTime);

			if (Input.GetButton(Keys.D).State == Laser.Input.ButtonState.Pressing)
				ShowDebug = !ShowDebug;

			base.Update(gameTime);
			}

		void ICodeBlockScheduler.ScheduleBlock(CodeBlockScheduleMode mode, params CodeBlock[] codeBlock)
			{
			Queue<QueuedCodeBlock> Queue;

			if (mode == CodeBlockScheduleMode.Next)
				Queue = _BlockQueueStack.Peek();

			else if (mode == CodeBlockScheduleMode.Child)
				{
				Queue = new Queue<QueuedCodeBlock>();
				_BlockQueueStack.Push(Queue);
				}

			else
				throw new ArgumentOutOfRangeException(nameof(mode));

			foreach (var block in codeBlock)
				{
				var QueuedBlock = new QueuedCodeBlock { Code = block };

				if (block is CreditsCodeBlock)
					QueuedBlock.TransitionFactory = (a, b) => new CrossFadeTransitionCodeBlock(a, b, TimeSpan.FromSeconds(0.5));

				Queue.Enqueue(QueuedBlock);
				}

			_ScheduleModified = true;
			}

		private CodeBlock GetBlock(out Func<CodeBlock, CodeBlock, TransitionCodeBlock> transitionFactory)
			{
			CodeBlock CurrentBlock;

			while (true)
				{
				CurrentBlock = GetBlockInner(out transitionFactory);

				// Same block as before
				if (ReferenceEquals(_LastBlock, CurrentBlock))
					return CurrentBlock;

				// Different block
				_LastBlock?.OnStop();

				if (CurrentBlock == null)
					return null;

				_ScheduleModified = false;
				CurrentBlock?.Start(this);

				if (!_ScheduleModified)
					break;

				//CurrentBlock.OnStop();
				}

			return CurrentBlock;
			}

		private CodeBlock GetBlockInner(out Func<CodeBlock, CodeBlock, TransitionCodeBlock> transitionFactory)
			{
			transitionFactory = default;

			while (true)
				{
				if (!_BlockQueueStack.TryPeek(out var currentQueue))
					return null;

				while (true)
					{
					if (!currentQueue.TryPeek(out var currentBlock))
						{
						// End of queue. Can pop?
						_BlockQueueStack.Pop();
						break;
						}

					// Found a queue with something in it

					if (currentBlock.Code.IsFinished)
						{
						// Finished, next block?
						currentQueue.Dequeue();
						continue;
						}

					transitionFactory = currentBlock.TransitionFactory;
					return currentBlock.Code;
					}
				}
			}

		protected override void Draw(GameTime gameTime)
			{
			GraphicsDevice.SetRenderTarget(_Target);
			_SpriteBatch.Begin();
			if (_TransitionCodeBlock != null)
				_TransitionCodeBlock.Draw(GraphicsDevice, _SpriteBatch, gameTime);
			else
				_CurrentBlock?.Draw(GraphicsDevice, _SpriteBatch, gameTime);
			_SpriteBatch.End();

			GraphicsDevice.SetRenderTarget(null);

			_SpriteBatch.Begin(samplerState: SamplerState.PointClamp);
			
			_SpriteBatch.Draw(_Target, GraphicsDevice.Viewport.Bounds, Color.White);

			if (ShowDebug)
				DrawDebug();

			_SpriteBatch.End();

			base.Draw(gameTime);

			_FrameCounter.Update((Single)gameTime.ElapsedGameTime.TotalSeconds);
			}

		private void DrawDebug()
			{
			var Lines = new List<String> { String.Empty };

			// FPS
			Lines.Add($"FPS: {_FrameCounter.AverageFramesPerSecond}");
			Lines.Add("");

			// Mouse
			Lines.Add(MousePosition.ToString());
			Lines.Add("");

			// Blocks
			var Queues = _BlockQueueStack.ToArray();
			for (var qi = 0; qi < Queues.Length; qi++)
				{
				var Blocks = Queues[qi].ToArray();

				for (var bi = 0; bi < Blocks.Length; bi++)
					Lines.Add(Blocks[bi].Code.ToString());

				Lines.Add(qi == Queues.Length - 1 ? "" : "^^^");
				}

			var MaxLength = Lines.Max(l => l.Length);

			_SpriteBatch.DrawRectangle(new Rectangle(0, 0, 16 + MaxLength * 10, 16 * Lines.Count), new Color(0, 0, 0, 220));

			for (var i = 0; i < Lines.Count; i++)
				_SpriteBatch.DrawString(SystemFont, Lines[i], new Vector2(16, i * 16), Color.Wheat);
			}

		internal Point ScreenToGame(Point position)
			{
			var X = (Int32)(((Single)position.X / Window.ClientBounds.Width) * 320f);
			var Y = (Int32)(((Single)position.Y / Window.ClientBounds.Height) * 200f);
			return new Point(X, Y);
			}

		internal Vector2 ScreenToGame(Vector2 position)
			{
			var X = position.X / Window.ClientBounds.Width * 320f;
			var Y = position.Y / Window.ClientBounds.Height * 200f;
			return new Vector2(X, Y);
			}
		}
	}
