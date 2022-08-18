using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Laser
	{
	public class LaserGame : Game
		{
		private GraphicsDeviceManager _graphics;
		private SpriteBatch _SpriteBatch;
		private RenderTarget2D _Target;

		private FrameCounter _frameCounter = new FrameCounter();

		private SpriteFont _systemFont;

		private Queue<CodeBlock> _Blocks = new Queue<CodeBlock>();
		private CodeBlock _CurrentBlock;
		
		public LaserGame()
			{
			Content.RootDirectory = "Content";

			_graphics = new GraphicsDeviceManager(this);
			_graphics.PreferredBackBufferWidth = 320 * 3;
			_graphics.PreferredBackBufferHeight = 200 * 3;
			_graphics.ApplyChanges();

			TargetElapsedTime = TimeSpan.FromMilliseconds(1000d / 30d);
			IsMouseVisible = true;
			}

		protected override void Initialize()
			{
			_Target = new RenderTarget2D(GraphicsDevice, 320, 200);
			_SpriteBatch = new SpriteBatch(GraphicsDevice);

			Window.Title = "LASER";

			_Blocks.Enqueue(new BlackPauseCodeBlock(this, TimeSpan.FromSeconds(1)));
			_Blocks.Enqueue(new LogoCodeBlock(this));
			_Blocks.Enqueue(new LevelBlock(this, 0));

			base.Initialize();
			}

		protected override void LoadContent()
			{
			_systemFont = Content.Load<SpriteFont>("SystemFont");
			}

		protected override void Update(GameTime gameTime)
			{
			var Block = GetCurrentBlock();

			if (Block == null)
				{
				Exit();
				return;
				}

			Block.Update(gameTime);

			base.Update(gameTime);
			}

		private CodeBlock GetCurrentBlock()
			{
			var IsNewBlock = false;

			while (_CurrentBlock == null || _CurrentBlock.IsFinished)
				{
				_CurrentBlock = _Blocks.Dequeue();
				IsNewBlock = true;
				}

			if (_CurrentBlock != null && IsNewBlock)
				{
				// Apply settings
				IsMouseVisible = _CurrentBlock.ShowMouse;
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
			_SpriteBatch.DrawString(_systemFont, fps, new Vector2(1, 1), Color.Wheat);
			
			_SpriteBatch.End();

			base.Draw(gameTime);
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