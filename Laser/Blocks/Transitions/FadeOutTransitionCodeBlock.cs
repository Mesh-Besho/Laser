using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal class FadeOutTransitionCodeBlock : TransitionCodeBlock
		{
		public FadeOutTransitionCodeBlock(CodeBlock oldBlock, CodeBlock newBlock, TimeSpan transitionTime)
			: base(oldBlock, newBlock, transitionTime, true, false)
			{
			}

		protected override void DrawTransition(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, RenderTarget2D oldTarget, RenderTarget2D newTarget)
			{
			var Offset = Math.Clamp(_ElapsedSeconds / _TransitionSeconds, 0f, 1f);

			spriteBatch.Draw(oldTarget, Vector2.Zero, Color.White);
			spriteBatch.DrawRectangle(new Rectangle(0, 0, 320, 200), new Color(0, 0, 0, Offset));
			}
		}
	}
