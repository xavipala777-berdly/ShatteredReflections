using System;
using UnityEngine;

namespace SR_MXM
{
    public interface ITransition
    {
        IState To { get; }
        IPredicate Condition { get; }
    }

    public abstract class FSMTransition
    {
        public IState To { get; protected set; }
        public abstract bool Evaluate();
    }

    public class FSMTransition<T> : FSMTransition
    {
        public readonly T Condition;

        public FSMTransition(IState to, T condition)
        {
            To = to;
            Condition = condition;
        }

        public override bool Evaluate()
        {
            var result = (Condition as Func<bool>)?.Invoke();
            if (result.HasValue) return result.Value;

            result = (Condition as IPredicate)?.Evaluate();
            if (result.HasValue) return result.Value;

            return false;
        }
    }
}
