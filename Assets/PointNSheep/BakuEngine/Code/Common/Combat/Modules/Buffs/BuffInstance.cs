using System;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Combat.ObjectBlackboard;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.Common.Utils
{
    public abstract class BuffInstance
    {
        protected Timer timeActive;
        protected abstract float? Duration { get; }

        protected IBuffPreset _preset;
        protected Observable<bool> IsTimeCritical;
        public IBuffPreset Preset => _preset;



        public virtual float RemainingTime { get => (Duration ?? float.PositiveInfinity) - timeActive.ElapsedSeconds; }
        
        public virtual float? CriticalRemainingTime => null;
        public bool IsInfinite => Duration == null;
        public abstract Sprite Icon { get; }

        public virtual void Reset()
        {
            timeActive.Restart();
            CheckCritical();
        }

        public int InstanceCounter { get; private set; } = 1;
        public bool ShouldShowIcon => Icon != null;

        public void AddInstanceCounter()
        {
            InstanceCounter++;
        }
        public bool RemoveInstanceCounter()
        {
            Debug.Assert(InstanceCounter > 0);
            InstanceCounter--;

            if(InstanceCounter == 0)
            {
                return true;
            } else
            {
                return false;
            }
        }

        public void Activate()
        {
            OnActivate();
            timeActive.Restart();
            CheckCritical();
        }
        public void Deactivate()
        {
            OnDeactivate();
        }
        protected abstract void OnActivate();
        protected abstract void OnDeactivate();
        public virtual void AfterActive() { }
        public void CheckCritical() {
            if (CriticalRemainingTime.HasValue) {
                bool critical = RemainingTime <= CriticalRemainingTime;
                if (IsTimeCritical.SetValue(critical)) {
                    OnTimeCriticalChanged(critical);
                }
            }
        }
        protected virtual void OnTimeCriticalChanged(bool value) {
        }
    }
    public abstract class BuffInstance<TPreset, TComponent> : BuffInstance where TPreset : IBuffPreset
    {
        private StatVariable durationMod;
        
        public new TPreset Preset { get; private set; }

        protected TComponent target { get; private set; }
        protected BuffHolder holder { get; private set; }
        public override Sprite Icon => Preset.Icon;

        protected override float? Duration {
            get {
                if (Preset.Duration.HasValue && durationMod != null) {
                    return durationMod.ApplyAsModifiers(Preset.Duration.Value);
                } else {
                    return Preset.Duration;
                }
            }
            
        }

        public void Init(BuffHolder holder, TPreset preset)
        {
            timeActive = Timer.CreateAndStart();
            target = holder.GetComponent<TComponent>();
            this.Preset = preset;
            this._preset = preset;
            this.holder = holder;
            if(this.Preset.Duration.HasValue && !string.IsNullOrEmpty(preset.DurationModifierStatId))
            {
                durationMod = holder.GetComponent<BlackboardComponent>().Blackboard[preset.DurationModifierStatId] as StatVariable;
            }
            Init();
        }

        protected abstract void Init();
    }

}