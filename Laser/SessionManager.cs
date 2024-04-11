using Laser.Entities;
using System;

namespace Laser
	{
	internal class SessionManager
		{
		private LaserGame _Game;

		public SessionManager(LaserGame game)
			{
			_Game = game;
			}

		public Session Current { get; private set; }

		public Session StartNew()
			{
			Current = new Session(_Game);
			return Current;
			}

		internal void Recover()
			{
			//throw new NotImplementedException();
			}
		}
	}