using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal delegate TransitionCodeBlock TransitionFactory(CodeBlock a, CodeBlock b);

	internal abstract class TransitionCodeBlock : CodeBlock
		{
		public CodeBlock OldBlock { get; }
		public CodeBlock NewBlock { get; }

		protected Effect TransitionEffect { get; set; }

		protected Single _ElapsedSeconds;
		protected Single _TransitionSeconds;

		private Boolean _RenderOldBlock;
		private Boolean _RenderNewBlock;
		private RenderTarget2D _OldTarget;
		private RenderTarget2D _NewTarget;

		public TransitionCodeBlock(CodeBlock oldBlock, CodeBlock newBlock, TimeSpan transitionTime, Boolean renderOldBlock, Boolean renderNewBlock)
			: base(newBlock.Game)
			{
			if (newBlock == null)
				throw new ArgumentNullException(nameof(newBlock));

			OldBlock = oldBlock;
			NewBlock = newBlock;

			_TransitionSeconds = (Single)transitionTime.TotalSeconds;
			_RenderOldBlock = renderOldBlock;
			_RenderNewBlock = renderNewBlock;
			}

		internal override void Update(GameTime gameTime)
			{
			_ElapsedSeconds += (Single)gameTime.ElapsedGameTime.TotalSeconds;

			if (_ElapsedSeconds >= _TransitionSeconds * 2 )
				{
				Finish();
				return;
				}

			// Not safe, blocks do not expect to keep getting updated. Need flag to indicate it's safe?
			//OldBlock?.Update(gameTime);

			if (NewBlock.IsFinished)
				{
				Finish();
				return;
				}

			NewBlock.Update(gameTime);
			}
		
		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
			{
			/*
			_SpriteBatch.Begin();
			_CurrentBlock?.Draw(GraphicsDevice, _SpriteBatch, gameTime);
			_SpriteBatch.End();
			*/

			var OldRenderTarget = graphicsDevice.RenderTargetCount > 0 ? (RenderTarget2D)graphicsDevice.GetRenderTargets()[0].RenderTarget : null;
			spriteBatch.End();

			if(_RenderOldBlock)
				{
				if (_OldTarget == null)
					_OldTarget = new RenderTarget2D(graphicsDevice, 320, 200);

				graphicsDevice.SetRenderTarget(_OldTarget);
				graphicsDevice.Clear(Color.Black);

				if (OldBlock != null)
					{
					spriteBatch.Begin();
					OldBlock.Draw(graphicsDevice, spriteBatch, gameTime);
					spriteBatch.End();
					}
				}

			if (_RenderNewBlock)
				{
				if (_NewTarget == null)
					_NewTarget = new RenderTarget2D(graphicsDevice, 320, 200);

				graphicsDevice.SetRenderTarget(_NewTarget);
				graphicsDevice.Clear(Color.Black);
				spriteBatch.Begin();
				NewBlock.Draw(graphicsDevice, spriteBatch, gameTime);
				spriteBatch.End();
				}

			graphicsDevice.SetRenderTarget(OldRenderTarget);
			spriteBatch.Begin(effect: TransitionEffect);
			DrawTransition(graphicsDevice, spriteBatch, _OldTarget, _NewTarget);
			}

		protected abstract void DrawTransition(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, RenderTarget2D oldTarget, RenderTarget2D newTarget);
		}
	}
