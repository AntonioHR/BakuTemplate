using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.StateMachines
{
    public abstract class StateMachine<TContext, TState> :
    IStateMachine<TContext, TState>
    where TState : State<TContext, TState> {
        public TState CurrentState { get; private set; }


        public TContext Context { get; private set; }
        public abstract TState GetDefaultState(TContext context);


        State<TContext, TState> IStateMachine<TContext, TState>.CurrentState => CurrentState;

        public void Begin(TContext context)
        {
            this.Context = context;
            ChangeState(GetDefaultState(context));
        }

        void IStateMachine<TContext, TState>.ExitTo(TState nextState)
        {
            ChangeState(nextState);
        }

        private void ChangeState(TState nextState)
        {
            //Debug.LogFormat("{2}: {0} -> {1}", CurrentState?.GetType()?.Name?? "null", nextState.GetType().Name, GetType().Name);
            Debug.Assert(nextState != null);
            if (CurrentState != null)
                ((IState<TContext, TState>)CurrentState).End();
            CurrentState = nextState;
            ((IState<TContext, TState>)CurrentState).Init(this);
            ((IState<TContext, TState>)nextState).OnEnter();
        }
    }
    public class State<TContext, TState> : IState<TContext, TState>
    where TState : State<TContext, TState> {
        private IStateMachine<TContext, TState> owner;
        protected TContext Context { get { return owner.Context; } }

        private Timer timer;

        protected virtual bool IsFinal => false;
        protected bool IsActive => owner.CurrentState == this;


        public float TimeInState => timer.ElapsedSeconds;

        public string DebugName => GetType().Name;

        protected void ExitTo(TState nextState)
        {
            if(IsFinal)
            {
                Debug.LogWarning("Trying to Exit a final state. This is not allowed. Ignoring it");
                return;
            }

            if (owner.CurrentState == this)
            {
                owner.ExitTo(nextState);
            } else
            {
                Debug.LogWarning($"Tried to move to state {nextState.GetType().Name} from {this.GetType().Name}, but had already changed to {owner.CurrentState.GetType().Name}");
            }
        }


        protected virtual void Begin() { }
        protected virtual void End() { }

        void IState<TContext, TState>.End()
        {
            timer.Pause();
            End();
        }

        void IState<TContext, TState>.OnEnter()
        {
            this.timer = Timer.CreateAndStart();
            Begin();
        }

        void IState<TContext, TState>.Init(StateMachine<TContext, TState> stateMachine)
        {
            this.owner = stateMachine;
        }
    }

    public interface IStateMachine<TContext, TState>
    where TState : State<TContext, TState>
    {
        TContext Context { get; }
        State<TContext, TState> CurrentState { get; }

        void ExitTo(TState nextState);
    }
    public interface IState<TContext, TState>
    where TState : State<TContext, TState>
    {
        void OnEnter();
        void End();
        void Init(StateMachine<TContext, TState> stateMachine);
    }
}