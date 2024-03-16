using System;
using Microsoft.Xna.Framework;

namespace Laser.Entities
{
    internal class DelayedActionEntity : Entity
    {
        private readonly double _DelaySeconds;
        private readonly Action<IEntityManager> _Callback;

        private double _ElapsedSeconds;

        public DelayedActionEntity(IEntityManager manager, TimeSpan delay, Action<IEntityManager> callback)
            : base(manager)
        {
            _DelaySeconds = delay.TotalSeconds;
            _Callback = callback;
        }

        internal override void Update(GameTime gameTime)
        {
            _ElapsedSeconds += gameTime.ElapsedGameTime.TotalSeconds;

            if (_ElapsedSeconds > _DelaySeconds)
            {
                _Callback(Manager);
                Finish();
                return;
            }

            base.Update(gameTime);
        }
    }
}