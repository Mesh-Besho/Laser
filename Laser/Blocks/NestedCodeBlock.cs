using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal class NestedCodeBlock : CodeBlock
		{
		private Queue<CodeBlock> _Blocks = new Queue<CodeBlock>();
		private CodeBlock _CurrentBlock;

		public NestedCodeBlock(LaserGame game, params CodeBlock[] children)
			: base(game)
			{
			foreach (var child in children)
				_Blocks.Enqueue(child);
			}

		internal override void Update(GameTime gameTime)
			{
			var Block = GetCurrentBlock();

			if (Block == null)
				{
				Finish();
				return;
				}

			Block.Update(gameTime);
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
				//IsMouseVisible = _CurrentBlock?.ShowMouse ?? true;
				}

			return _CurrentBlock;
			}

		internal override void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime)
			{
			_CurrentBlock?.Draw(graphicsDevice, spriteBatch, gameTime);
			}
		}
	}
