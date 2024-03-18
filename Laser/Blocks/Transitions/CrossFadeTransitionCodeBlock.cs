using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal class CrossFadeTransitionCodeBlock : TransitionCodeBlock
		{
		public CrossFadeTransitionCodeBlock(CodeBlock oldBlock, CodeBlock newBlock, TimeSpan transitionTime)
			: base(oldBlock, newBlock, transitionTime, true, true)
			{
			}

		protected override void DrawTransition(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, RenderTarget2D oldTarget, RenderTarget2D newTarget)
			{
			var Offset = Math.Clamp(_ElapsedSeconds / _TransitionSeconds, 0f, 1f);

			spriteBatch.Draw(oldTarget, Vector2.Zero, Color.White);
			spriteBatch.Draw(newTarget, Vector2.Zero, Color.White * Offset);
			}
		}
	}
