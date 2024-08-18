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
	public class LaserGame : Game, ICodeBlockScheduler
		{
		const Double DesiredFps = 30d;

		public static readonly Random Chaos = new Random();

		private GraphicsDeviceManager _GraphicsManager;
		private SpriteBatch _SpriteBatch;
		private RenderTarget2D _Target;

		private Point? _PlatformScreenSize;
		private Rectangle _Viewport;
		private Matrix _ScreenToViewport;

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

		private Stack<CodeBlockQueue> _BlockQueueStack;
		private CodeBlock _CurrentBlock;
		private CodeBlock _LastBlock;
		private TransitionCodeBlock _TransitionCodeBlock;
		private Boolean _ScheduleModified;

		internal Scoreboard Scoreboard { get; private set; }
		internal MusicManager MusicManager { get; private set; }

		private class QueuedCodeBlock
			{
			public QueuedCodeBlock(CodeBlock code, TransitionFactory transitionCross = null)
				{
				Code = code;
				TransitionIn = transitionCross;
				}

            public CodeBlock Code { get; set; }
			public Boolean IsChild { get; set; }
			public TransitionFactory TransitionIn { get; set; }
			}

		private class CodeBlockQueue : Queue<QueuedCodeBlock>
			{
			public CodeBlockQueue()
				: base(2)
				{
				}

            public CodeBlockQueue(IEnumerable<QueuedCodeBlock> collection)
				: base(collection)
				{
				}

			public TransitionFactory TransitionOut { get; set; }
			}

		/// <summary>
		/// Create a new Laser game controller.
		/// </summary>
		/// <param name="recommendedSize">Accurate screen size from native platform.</param>
		public LaserGame(Point? recommendedSize = null)
			{
			_PlatformScreenSize = recommendedSize;

			_GraphicsManager = new GraphicsDeviceManager(this);
			_GraphicsManager.PreparingDeviceSettings += (s, e) => ProvideDeviceSettings(e.GraphicsDeviceInformation);

			Content.RootDirectory = "Content";

			Options = new GameOptions();
			Options.Load();

			Scoreboard = new Scoreboard();
			Scoreboard.Load();

			MusicManager = new MusicManager(this);
			}

		private void ProvideDeviceSettings(GraphicsDeviceInformation e)
			{
			Point DisplaySize;

			// On mobile, must use the whole screen:
			// TODO: Desktop fullscreen as well?

			if (Platform.IsMobile && _PlatformScreenSize.HasValue)
				DisplaySize = _PlatformScreenSize.Value;

			else
				{
				// Otherwise figure out the best multiple that will fit on the screen:

				DisplaySize = _PlatformScreenSize ?? new Point(e.Adapter.CurrentDisplayMode.Width, e.Adapter.CurrentDisplayMode.Height);

				var MultiplesX = DisplaySize.X / 320;
				var MultiplesY = DisplaySize.Y / 200;
				var ChosenMultiple = Math.Min(MultiplesX, MultiplesY);

				DisplaySize = new Point(320 * ChosenMultiple, 200 * ChosenMultiple);
				}

			e.PresentationParameters.BackBufferWidth = DisplaySize.X;
			e.PresentationParameters.BackBufferHeight = DisplaySize.Y;

			_Viewport = ScaleWithinBounds(new Point(320, 200), new Rectangle(0, 0, DisplaySize.X, DisplaySize.Y), out _);

			// Create matrix to transform screen coordinates to viewport coordinates
			_ScreenToViewport =
				Matrix.CreateTranslation(-_Viewport.X, -_Viewport.Y, 1f) *
				Matrix.CreateScale((Single)DisplaySize.X / _Viewport.Width, (Single)DisplaySize.Y / _Viewport.Height, 1f);
			}

		protected override void Initialize()
			{
			TargetElapsedTime = TimeSpan.FromMilliseconds(1000d / DesiredFps);
			IsFixedTimeStep = true;
			IsMouseVisible = true;

			_Target = new RenderTarget2D(GraphicsDevice, 320, 200);
			_SpriteBatch = new SpriteBatch(GraphicsDevice);

			Window.Title = "LASER";

			base.Initialize();

			Input = new InputStateManager(this);

			Exiting += (s, e) => NotifyExiting();

			_BlockQueueStack = new Stack<CodeBlockQueue>();
			PushInitialBlocks();
			}

		public void NotifyExiting()
			{
			// If we're exiting whilst a level block is still active, it's probably unexpected. Try to autosave.

			if (_CurrentBlock is LevelCodeBlock levelBlock)
				levelBlock.AutoSave();
			}

		private void PushInitialBlocks()
			{
			var InitialBlocks = new List<CodeBlock>();

			// If we have a recovered session, jump right back into it. Skip all logos and things

			SaveFile RecoverySave;
			try { RecoverySave = OpenSaveSlot(SaveFileSlot.Auto, FileAccess.Read); }
			catch { RecoverySave = null; }

			if (RecoverySave != null)
				{
				using (RecoverySave)
					{
					var RecoveredBlock = LevelCodeBlock.Load(this, RecoverySave);
					InitialBlocks.Add(RecoveredBlock);
					}
				}

			else
				{
				// Otherwise start with logos

				InitialBlocks.Add(new BlackPauseCodeBlock(this, TimeSpan.FromSeconds(1)));
				InitialBlocks.Add(Options.IsStrictClassicMode ? new LogoClassicCodeBlock(this) : new LogoModernCodeBlock(this));
				}

			// Always proceed to menu
			InitialBlocks.Add(new MainMenuCodeBlock(this));

			var WrappedBlocks = InitialBlocks.Select(c => new QueuedCodeBlock(c));
			_BlockQueueStack.Push(new CodeBlockQueue(WrappedBlocks));
			}

		protected override void LoadContent()
			{
			SystemFont = Content.Load<SpriteFont>("SystemFont");
			GameFont = FontHelper.LoadDqbFont(GraphicsDevice, Platform.GetAssetBytes(Path.Combine("Content", "HITECH.fnt")));
			EgaFont = FontHelper.LoadFonFont(GraphicsDevice, Platform.GetAssetBytes(Path.Combine("Content", "EGA.fnt")));
			EgaBoldFont = FontHelper.LoadFonFont(GraphicsDevice, Platform.GetAssetBytes(Path.Combine("Content", "EGA.fnt")), bold: true);
			EgaItalicFont = FontHelper.LoadFonFont(GraphicsDevice, Platform.GetAssetBytes(Path.Combine("Content", "EGA.fnt")), italic: true);
			EgaBoldItalicFont = FontHelper.LoadFonFont(GraphicsDevice, Platform.GetAssetBytes(Path.Combine("Content", "EGA.fnt")), bold: true, italic: true);

			using (var pack = PackFile.Open(Platform.GetAssetBytes(Path.Combine(Content.RootDirectory, "Laser.ldt"))))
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
			IsMouseVisible = code == null || code.MouseMode == CodeBlockMouseMode.SystemCursor || !IsActive;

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
#if ANDROID
				// On Android we cannot actually exit the process, so just reset to initial code blocks. MonoGame will pop our activiy off
				// the stack, which looks like 'exiting'. If user resumes the app it will seem like a fresh start.

				PushInitialBlocks();
#endif

				Exit();
				return;
				}

			// Classic does not have transitions
			if (!Options.IsStrictClassicMode && !ReferenceEquals(_LastBlock, _CurrentBlock) && transitionFactory != null)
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

			if (Input.GetButton(Keys.F12).State == Laser.Input.ButtonState.Pressing)
				{
				using (var output = File.OpenWrite(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), $"LaserScreenshot{DateTime.UtcNow.Ticks}.png")))
					_Target.SaveAsPng(output, _Target.Width, _Target.Height);
				}

			if (IsActive)
				MousePosition = ViewportToGame(Input.MousePosition).ToVector2();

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

			MusicManager.Update(gameTime);

			base.Update(gameTime);
			}

		void ICodeBlockScheduler.ScheduleNext(CodeBlock codeBlock, TransitionFactory transition)
			{
			var Queue = _BlockQueueStack.Peek();

			var QueuedBlock = new QueuedCodeBlock(codeBlock, transition);
			Queue.Enqueue(QueuedBlock);

			_ScheduleModified = true;
			}

		void ICodeBlockScheduler.ScheduleChild(CodeBlock codeBlock, TransitionFactory transitionIn, TransitionFactory transitionOut)
			{
			var Queue = new CodeBlockQueue { TransitionOut = transitionOut };
			_BlockQueueStack.Push(Queue);

			var QueuedBlock = new QueuedCodeBlock(codeBlock, transitionIn) { IsChild = true };
			Queue.Enqueue(QueuedBlock);

			_ScheduleModified = true;
			}

		void ICodeBlockScheduler.RemoveAll(Boolean suppressTransition)
			{
			var Queue = _BlockQueueStack.Peek();
			var Code = Queue.Peek();

			// Remove all blocks except current one
			Queue.Clear();
			Queue.Enqueue(Code);

			// Suppress outgoing transition if requested
			if (suppressTransition)
				Queue.TransitionOut = null;
			}

		private CodeBlock GetBlock(out TransitionFactory transition)
			{
			CodeBlock CurrentBlock;

			while (true)
				{
				CurrentBlock = GetBlockInner(out transition, out var isChild);

				// Same block as before
				if (ReferenceEquals(_LastBlock, CurrentBlock))
					return CurrentBlock;

				// Different block
				_LastBlock?.Stop();

				if (CurrentBlock == null)
					return null;

				_ScheduleModified = false;
				CurrentBlock?.Start(this, isChild);

				if (!_ScheduleModified)
					break;

				//CurrentBlock.OnStop();
				}

			return CurrentBlock;
			}

		private CodeBlock GetBlockInner(out TransitionFactory transition, out Boolean isNewChild)
			{
			transition = default;
			isNewChild = false;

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
						transition = currentQueue.TransitionOut;
						break;
						}

					// Found a queue with something in it

					if (currentBlock.Code.IsFinished)
						{
						// Finished, next block?
						currentQueue.Dequeue();
						continue;
						}

					if (transition == null)
						transition = currentBlock.TransitionIn;

					isNewChild = currentBlock.IsChild;
					return currentBlock.Code;
					}
				}
			}

		protected override void Draw(GameTime gameTime)
			{
			// Draw everything that renders to the 'virtual' 320x200 screen
			GraphicsDevice.SetRenderTarget(_Target);
			_SpriteBatch.Begin();

			if (_TransitionCodeBlock != null)
				_TransitionCodeBlock.Draw(GraphicsDevice, _SpriteBatch, gameTime);
			else
				_CurrentBlock?.Draw(GraphicsDevice, _SpriteBatch, gameTime);

			_SpriteBatch.End();

			// Draw everything that renders to the actual screen
			GraphicsDevice.SetRenderTarget(null);
			_SpriteBatch.Begin(samplerState: SamplerState.PointClamp);

			_SpriteBatch.Draw(_Target, _Viewport, Color.White);

			if (ShowDebug)
				DrawDebug();

			MusicManager.Draw(GraphicsDevice, _SpriteBatch, gameTime);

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

		public static Rectangle ScaleWithinBounds(Point source, Rectangle bounds, out Double scale)
			{
			var Size = ScaleWithinBounds(source, bounds.Size, out scale);

			var XOffset = bounds.Width / 2 - Size.X / 2;
			var YOffset = bounds.Height / 2 - Size.Y / 2;

			return new Rectangle(bounds.X + XOffset, bounds.Y + YOffset, Size.X, Size.Y);
			}

		public static Point ScaleWithinBounds(Point source, Point bounds, out Double scale)
			{
			var HorizontalScale = (Double)bounds.X / source.X;
			var VerticalScale = (Double)bounds.Y / source.Y;

			scale = System.Math.Min(HorizontalScale, VerticalScale);

			return new Point((Int32)(source.X * scale), (Int32)(source.Y * scale));
			}

		internal Point ViewportToGame(Point position)
			{
			var X = (Int32)(((Single)position.X / Window.ClientBounds.Width) * 320f);
			var Y = (Int32)(((Single)position.Y / Window.ClientBounds.Height) * 200f);
			return new Point(X, Y);
			}

		internal Vector2 ViewportToGame(Vector2 position)
			{
			var X = position.X / Window.ClientBounds.Width * 320f;
			var Y = position.Y / Window.ClientBounds.Height * 200f;
			return new Vector2(X, Y);
			}

		internal Point ScreenToViewport(Point position)
			{
			var MM = Matrix.CreateTranslation(new Vector3(position.X, position.Y, 0f));
			var TMM = MM * _ScreenToViewport;
			return new Point((Int32)TMM.Translation.X, (Int32)TMM.Translation.Y);
			}

		internal SaveFile OpenSaveSlot(SaveFileSlot slot, FileAccess access)
			{
			var FilePath = GetSaveFilePath(slot);

			if (access == FileAccess.Read && !File.Exists(FilePath))
				return null;

			return new SaveFile(FilePath, access);
			}

		internal void DeleteSaveSlot(SaveFileSlot slot)
			{
			var FilePath = GetSaveFilePath(slot);
			try { File.Delete(FilePath); }
			catch { /* Ignore */ }
			}

		private String GetSaveFilePath(SaveFileSlot slot)
			{
			var FileName = slot == SaveFileSlot.Quick ? "QuickSave.dat" : "AutoSave.dat";
			return Path.Combine(Platform.GetUserDataPath(), FileName);
			}
		}
	}
