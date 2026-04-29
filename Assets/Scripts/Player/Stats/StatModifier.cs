using System;

namespace SR_MXM
{

    public class BasicStatModifier : StatModifier
    {
        readonly StatType type;
        readonly Func<int, int> op;

        public BasicStatModifier(StatType type, Func<int, int> op) : base(-1)
        {
            this.type = type;
            this.op = op;
        }
        public BasicStatModifier(StatType type, float duration, Func<int, int> op) : base(duration)
        {
            this.type = type;
            this.op = op;
        }

        public override void Handle(object sender, Query query)
        {
            if(query.StatType == type)
            {
                query.Value = op(query.Value);
            }
        }

    }
    public abstract class StatModifier : IDisposable {
        public bool MarkedForRemoval;

        readonly CountdownTimer _timer;

        protected StatModifier(float duration) {
            if (duration <= 0) return;
            _timer = new CountdownTimer(duration);
            _timer.OnTimerStop += () => MarkedForRemoval = true;
            _timer.Start();
        }

        public void Update(float deltatime) => _timer?.Tick(deltatime);

        public event Action<StatModifier> OnDispose = delegate { };

        public void Dispose()
        {
            OnDispose.Invoke(this);
        }
        public abstract void Handle(object sender, Query query);
    }
}