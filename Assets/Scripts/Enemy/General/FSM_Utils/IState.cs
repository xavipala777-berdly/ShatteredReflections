using UnityEngine;

using System.Collections.Generic;

namespace SR_MXM
{
    public interface IState
    {
        void Update()
        {
        }

        void FixedUpdate()
        {
        }

        void OnEnter()
        {
        }

        void OnExit()
        {
        }
    }

    public class FSMStateNode
    {
        public IState State { get; }
        public HashSet<FSMTransition> Transitions { get; }

        public FSMStateNode(IState state)
        {
            State = state;
            Transitions = new HashSet<FSMTransition>();
        }

        public void AddTransition<T>(IState to, T predicate) => Transitions.Add(new FSMTransition<T>(to, predicate));
    }
}