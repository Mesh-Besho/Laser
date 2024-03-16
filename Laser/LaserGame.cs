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
	internal class LaserGame : Game
		{
		public static readonly Random Chaos = new Random();

		private GraphicsDeviceManager _graphics;
		private SpriteBatch _SpriteBatch;
		private RenderTarget2D _Target;

		public SpriteFont SystemFont { get; private set; }
		public SpriteFont GameFont { get; private set; }
		public Texture2D Pixel { get; private set; }

		private FrameCounter _frameCounter = new FrameCounter();

		internal GameOptions Options { get; }
		internal MouseState MouseInfo { get; private set; }
		internal Vector2 MousePosition { get; private set; }
		internal InputStateManager Input { get; private set; }

		private Queue<CodeBlock> _Blocks = new Queue<CodeBlock>();
		private CodeBlock _CurrentBlock;
		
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
			}

		protected override void Initialize()
			{
			_Target = new RenderTarget2D(GraphicsDevice, 320, 200);
			_SpriteBatch = new SpriteBatch(GraphicsDevice);

			Window.Title = "LASER";

			//_Blocks.Enqueue(new BlackPauseCodeBlock(this, TimeSpan.FromSeconds(1)));
			//_Blocks.Enqueue(new LogoCodeBlock(this));
			_Blocks.Enqueue(new MainMenuCodeBlock(this));
			
			base.Initialize();
			
			Input = new InputStateManager();
			}

		protected override void LoadContent()
			{
			SystemFont = Content.Load<SpriteFont>("SystemFont");
			GameFont = DqbHelper.LoadDqbFont(GraphicsDevice, Path.Combine(Content.RootDirectory, "HiTech.fnt"));

			using (var pack = PackFile.Open(Path.Combine(Content.RootDirectory, "Laser.ldt")))
				{
				var VgaPalette = pack.Contents.OfType<PackPaletteItem>().First().GetValue();
				ColorHelper.Initialize(VgaPalette);
				}

			Pixel = new Texture2D(GraphicsDevice, 1, 1);
			Pixel.SetData(new[] { Color.White });

			DrawHelper.Initialize(Pixel);
			}

		protected override void Update(GameTime gameTime)
			{
			var Block = GetCurrentBlock();

			if (Block == null)
				{
				Exit();
				return;
				}

			Input.Update(gameTime.ElapsedGameTime);
			MouseInfo = Mouse.GetState();
			MousePosition = ScreenToGame(MouseInfo.Position).ToVector2();

			Block.Update(gameTime);

			base.Update(gameTime);
			}

		private CodeBlock GetCurrentBlock()
			{
			var IsNewBlock = false;

			while (_CurrentBlock == null || _CurrentBlock.IsFinished)
				{
				if (_CurrentBlock?.Successor != null)
					{
					_CurrentBlock = _CurrentBlock.Successor;
					IsNewBlock = true;
					break;
					}

				if (!_Blocks.TryDequeue(out var block))
					{
					_CurrentBlock = null;
					break;
					}

				_CurrentBlock = block;
				IsNewBlock = true;
				}

			if (_CurrentBlock != null && IsNewBlock)
				{
				// Apply settings
				IsMouseVisible = _CurrentBlock?.ShowMouse ?? true;
				}

			return _CurrentBlock;
			}

		protected override void Draw(GameTime gameTime)
			{
			GraphicsDevice.SetRenderTarget(_Target);

			_SpriteBatch.Begin();
			_CurrentBlock?.Draw(GraphicsDevice, _SpriteBatch, gameTime);
			_SpriteBatch.End();

			GraphicsDevice.SetRenderTarget(null);

			_SpriteBatch.Begin(samplerState: SamplerState.PointClamp);
			
			_SpriteBatch.Draw(_Target, GraphicsDevice.Viewport.Bounds, Color.White);

			var deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
			_frameCounter.Update(deltaTime);
			var fps = string.Format("FPS: {0}", _frameCounter.AverageFramesPerSecond);
			_SpriteBatch.DrawString(SystemFont, fps, new Vector2(1, 1), Color.Wheat);

			var Ms = Mouse.GetState().Position;
			_SpriteBatch.DrawString(SystemFont, ScreenToGame(Ms).ToString(), new Vector2(1, 16), Color.Wheat);

			_SpriteBatch.End();

			base.Draw(gameTime);
			}

		internal Point ScreenToGame(Point position)
			{
			var X = (Int32)(((Single)position.X / Window.ClientBounds.Width) * 320f);
			var Y = (Int32)(((Single)position.Y / Window.ClientBounds.Height) * 200f);
			return new Point(X, Y);
			}
		}

	public class FrameCounter
		{
		public FrameCounter()
			{
			}

		public long TotalFrames { get; private set; }
		public float TotalSeconds { get; private set; }
		public float AverageFramesPerSecond { get; private set; }
		public float CurrentFramesPerSecond { get; private set; }

		public const int MAXIMUM_SAMPLES = 100;

		private Queue<float> _sampleBuffer = new Queue<float>();

		public  bool Update(float deltaTime)
			{
			CurrentFramesPerSecond = 1.0f / deltaTime;

			_sampleBuffer.Enqueue(CurrentFramesPerSecond);

			if (_sampleBuffer.Count > MAXIMUM_SAMPLES)
				{
				_sampleBuffer.Dequeue();
				AverageFramesPerSecond = _sampleBuffer.Average(i => i);
				}
			else
				{
				AverageFramesPerSecond = CurrentFramesPerSecond;
				}

			TotalFrames++;
			TotalSeconds += deltaTime;
			return true;
			}
		}
	}