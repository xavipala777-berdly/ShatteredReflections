using UnityEngine;

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SR_MXM
{
    public class FiniteStateMachine
    {
        private FSMStateNode _currentNode;

        private readonly Dictionary<IState, FSMStateNode> _nodes = new();
        private readonly HashSet<FSMTransition> _anyTransition = new();

        public IState CurrentState => _currentNode.State;

        private bool _isDebugMode = false;

        public void Update()
        {
            if (_isDebugMode) Debug.Log($"Current state: {_currentNode.State.GetType().Name}");

            var transition = GetTransition();

            if (_isDebugMode) Debug.Log($"Transition: {transition?.To.GetType().Name}");

            if (transition != null)
            {
                ChangeState(transition.To);
                if (_isDebugMode) Debug.Log($"Changing state to {transition.To.GetType().Name}");
                foreach (var node in _nodes.Values)
                {
                    ResetActionPredicateFlags(node.Transitions);
                }

                ResetActionPredicateFlags(_anyTransition);
            }

            _currentNode.State?.Update();
        }

        public void FixedUpdate()
        {
            _currentNode.State?.FixedUpdate();
        }

        public void SetState(IState state)
        {
            _currentNode = _nodes[state];
            _currentNode.State.OnEnter();
        }

        public void AddTransitionWithCondition(IState from, IState to, Func<bool> condition) =>
            AddTransition(from, to, condition);

        public void AddTransition<T>(IState from, IState to, T predicate)
        {
            GetOrAddNode(from).AddTransition(GetOrAddNode(to).State, predicate);
        }

        public void AddAnyTransitionWithCondition(IState to, Func<bool> condition) =>
            AddAnyTransition(to, condition);

        public void AddAnyTransition<T>(IState to, T predicate)
        {
            _anyTransition.Add(new FSMTransition<T>(GetOrAddNode(to).State, predicate));
        }

        private FSMStateNode GetOrAddNode(IState state)
        {
            var node = _nodes.GetValueOrDefault(state);
            if (node == null)
            {
                node = new FSMStateNode(state);
                _nodes[state] = node;
            }

            return node;
        }

        private void ResetActionPredicateFlags(IEnumerable<FSMTransition> transitions)
        {
            foreach (var transition in transitions.OfType<FSMTransition<ActionPredicate>>())
            {
                transition.Condition.Flag = false;
            }
        }

        private void ChangeState(IState state)
        {
            if (state == _currentNode.State) return;


            var previousState = _currentNode.State;
            var nextNode = _nodes[state];
            var nextState = nextNode.State;

            previousState?.OnExit();
            _currentNode = nextNode;
            nextState.OnEnter();
        }

        private FSMTransition GetTransition()
        {
            foreach (var transition in _anyTransition)
            {
                if (transition.Evaluate()) return transition;
            }

            foreach (var transition in _currentNode.Transitions)
            {
                if (transition.Evaluate()) return transition;
            }

            return null;
        }

        public List<FSMStateNode> GetNodes() => _nodes.Values.ToList();

        public void PrintFSM()
        {
            foreach (var n in GetNodes())
                Debug.Log($"FSM node: {n.State.GetType().Name}");
        }
    }
}