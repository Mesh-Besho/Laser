using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal abstract class CodeBlock
		{
		public LaserGame Game { get; }

		public CodeBlock(LaserGame game)
			{
			Game = game;
			}

		public virtual Boolean ShowMouse => true;

		public Boolean IsFinished { get; private set; }
		public CodeBlock Successor { get; private set; }

		protected void Finish()
			{
			IsFinished = true;
			}

        protected void Finish(CodeBlock successor)
			{
			Successor = successor;
			Finish();
			}

        internal abstract void Update(GameTime gameTime);

		internal abstract void Draw(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, GameTime gameTime);
		}
	}
