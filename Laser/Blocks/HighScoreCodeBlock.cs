using System;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MeshBesho.MonoQB.Blocks;
using Laser.Entities;

using ButtonState = MeshBesho.MonoQB.Input.ButtonState;

namespace Laser
	{
	internal class HighScoreCodeBlock : EntitiesCodeBlock
		{
		public new LaserGame Game => (LaserGame)base.Game;

		private TextEntity _EntryText;
		private Session _Session;

		public HighScoreCodeBlock(LaserGame game, Session session)
			: base(game)
			{
			_Session = session;

			AddEntity(new BouncingFuzzEntity(this));
			AddEntity(new TextEntity(this, "N E W   H I G H   S C O R E !", TextEntity.Center, 10, game.GameFont, 15));
			AddEntity(new TextEntity(this, "Please Enter Your Name:", TextEntity.Center, 40, game.GameFont, 15));

			UpdateEntryText(String.Empty);
			}

		private Boolean ShowKb = true;

		protected override void OnStart()
			{
			base.OnStart();

			Game.MusicManager.Play("ScoreboardMusic");
			}

		protected override void Update(GameTime gameTime)
			{
			base.Update(gameTime);

#if ANDROID
			if (ShowKb)
				{
				ShowKb = false;
				var InputTask = KeyboardInput.Show("Enter name", String.Empty);
				InputTask.ContinueWith(t => OnNameEntered(t.Result), TaskContinuationOptions.OnlyOnRanToCompletion);
				InputTask.ContinueWith(t => OnNameNotProvided(), TaskContinuationOptions.NotOnRanToCompletion);
				}

			if (Game.Input.GetButton(MeshBesho.MonoQB.Input.HardwareButton.Back).IsPressing)
				OnNameNotProvided();

			return;
#endif

			foreach (var key in Game.Input.GetKeyboard())
				{
				if (key.Value.State != ButtonState.Pressing)
					continue;

				if (key.Key == Keys.Delete || key.Key == Keys.Back)
					{
					if (_EntryText.Text.Length == 0)
						continue;

					UpdateEntryText(_EntryText.Text[..^1]);
					}

				else if (key.Key == Keys.Enter)
					{
					OnNameEntered(_EntryText.Text);
					return;
					}

				if (_EntryText.Text.Length >= 20)
					continue;

				if (key.Key >= Keys.A && key.Key <= Keys.Z)
					UpdateEntryText(_EntryText.Text + key.Key.ToString());

				else if (key.Key >= Keys.D0 && key.Key <= Keys.D9)
					UpdateEntryText(_EntryText.Text + key.Key.ToString()[1]);

				else if (key.Key == Keys.Space)
					UpdateEntryText(_EntryText.Text + " ");
				}
			}

		private void UpdateEntryText(String text)
			{
			_EntryText?.Finish();
			_EntryText = new TextEntity(this, text, -1, 96, Game.GameFont, 15);
			AddEntity(_EntryText);
			}

		private void OnNameEntered(String text)
			{
			// Null means user cancelled. Empty string is literal empty string.
			if (text == null)
				{
				OnNameNotProvided();
				return;
				}

			var SafeText = text.Trim().Replace("\n", "");
			SafeText = SafeText.Substring(0, Math.Min(SafeText.Length, 20));

			if (SafeText != text || SafeText.Length == 0)
				{
				ShowKb = true;
				return;
				}

			Game.Scoreboard.SubmitScore(_Session.LocalPlayer, SafeText);
			Game.Scoreboard.Save();

			OnComplete();
			}

		private void OnNameNotProvided()
			{
			// User declined to enter their name
			OnComplete();
			}

		private void OnComplete()
			{
			// Proceed to show the (now updated) score table
			Finish(new ScoreboardCodeBlock(Game));
			}
		}
	}
