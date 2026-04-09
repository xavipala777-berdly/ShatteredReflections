using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SR_MXM
{
    public interface IPredicate
    {
        bool Evaluate();
    }

    public class And : IPredicate
    {
        [SerializeField] private readonly List<IPredicate> _rules = new();
        public bool Evaluate() => _rules.All(r => r.Evaluate());
    }

    public class Or : IPredicate
    {
        [SerializeField] private readonly List<IPredicate> _rules = new();
        public bool Evaluate() => _rules.Any(r => r.Evaluate());
    }

    public class Not : IPredicate
    {
        [SerializeField] IPredicate _rule;
        public bool Evaluate() => !_rule.Evaluate();
    }

    public class FunctionPredicate : IPredicate
    {
        private readonly Func<bool> _func;
        public FunctionPredicate(Func<bool> func) => _func = func;
        public bool Evaluate() => _func.Invoke();
    }

    public class ActionPredicate : IPredicate
    {
        public bool Flag;

        public ActionPredicate(ref Action eventReact) => eventReact += () => { Flag = true; };

        public bool Evaluate()
        {
            bool aux = Flag;
            Flag = false;
            return aux;
        }
    }
}
   