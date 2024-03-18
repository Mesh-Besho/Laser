using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Laser
	{
	internal class FadeInTransitionCodeBlock : TransitionCodeBlock
		{
		public FadeInTransitionCodeBlock(CodeBlock oldBlock, CodeBlock newBlock, TimeSpan transitionTime)
			: base(oldBlock, newBlock, transitionTime, false, true)
			{
			}

		protected override void DrawTransition(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch, RenderTarget2D oldTarget, RenderTarget2D newTarget)
			{
			var Offset = 1f - Math.Clamp(_ElapsedSeconds / _TransitionSeconds, 0f, 1f);

			spriteBatch.Draw(newTarget, Vector2.Zero, Color.White);
			spriteBatch.DrawRectangle(new Rectangle(0, 0, 320, 200), new Color(0, 0, 0, Offset));
			}
		}
	}
