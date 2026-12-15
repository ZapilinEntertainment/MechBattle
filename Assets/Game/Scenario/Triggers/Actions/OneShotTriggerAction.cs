namespace ZE.MechBattle.Scenario
{
    internal abstract class OneShotTriggerAction : ITriggerAction
    {
        protected bool IsActivated { get; private set;   } = false;

        public TriggerUpdateResult Execute()
        {
            if (!IsActivated && TryActivate(out var result))
            {
                IsActivated = true;
                return result;
            }
            else
            {
                return TriggerUpdateResult.ContinueExecution;
            }
        }

        public abstract bool TryActivate(out TriggerUpdateResult result);

        public virtual void Start() { }

        public virtual void Stop() { }

        public virtual void Dispose() { }
    }
}
