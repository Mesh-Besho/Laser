using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal class SlideTransitionCodeBlock : TransitionCodeBlock
		{
		public SlideTransitionCodeBlock(CodeBlock oldBlock, CodeBlock newBlock, TimeSpan transitionTime)
			: base(oldBlock, newBlock, transitionTime, true, true)
			{
			}

		protected override void DrawTransition(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, RenderTarget2D oldTarget, RenderTarget2D newTarget)
			{
			var Offset = 0 - Math.Clamp(_ElapsedSeconds / _TransitionSeconds * 320, 0, 320);

			spriteBatch.Draw(oldTarget, new Vector2(Offset, 0), Color.White);
			spriteBatch.Draw(newTarget, new Vector2(Offset + 320, 0), Color.White);
			}
		}
	}
