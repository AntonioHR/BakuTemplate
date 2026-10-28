using System;
using CleverCrow.Fluid.BTs.Tasks;
using CleverCrow.Fluid.BTs.Trees;
using DG.Tweening;
using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Agents {
    public static class BTAgentUtils {

        #region Full Trees
        public static BehaviorTreeBuilder MoveToTargetTree(this FlockingSeeker2D seeker,
            Transform target, bool approachMode = true)
        {
            return seeker.gameObject
                .StartTree()
                .Sequence("moveSequence")
                .MoveToTarget(seeker, target, approachMode)
                .End();
        }
        public static BehaviorTreeBuilder StandStillTree(this FlockingSeeker2D seeker, float waitTime = 1)
        {
            return seeker.gameObject.StartTree()
                .Sequence("moveSequence")
                .ClearMovementTarget(seeker)
                .WaitTime(waitTime)
                .End();
        }
        #endregion
        
        #region Fluent Tree Builders

        public static BehaviorTreeBuilder NodeWithCondition(this BehaviorTreeBuilder builder, BehaviorTreeBuilder subTree, Func<bool> condition)
        {
            if (condition != null) {
                return builder
                    .Sequence()
                    .Condition($"Condition {condition.GetType().Name}", condition)
                    .Splice(subTree.Build())
                    .End();
            } else
            {
                return builder;
            }
        }
        public static BehaviorTreeBuilder NullTree(this GameObject gameObject)
        {
            return gameObject.StartTree();
        }
        public static BehaviorTreeBuilder StartTree(this GameObject gameObject)
        {
            return new BehaviorTreeBuilder(gameObject);
        }
        
        
        public static BehaviorTreeBuilder StayInPlace(this BehaviorTreeBuilder builder, FlockingSeeker2D seeker, float duration, Vector3? lookDirection = null)
        {
            return builder.PerformWithCallback((cb) => seeker.StopFor(duration, lookDirection, cb));
        }

        public static BehaviorTreeBuilder ClearMovementTarget(this BehaviorTreeBuilder builder, FlockingSeeker2D seeker)
        {
            return builder.Do("Stop Movement", seeker.ClearTarget);
        }
        public static BehaviorTreeBuilder MoveToTarget(this BehaviorTreeBuilder builder, FlockingSeeker2D seeker, Transform target, bool approachMode = true) {
            return builder
                .Do(()=>DoSetTarget(seeker, target, approachMode))
                .Do(seeker.WaitReachedTarget);
        }   
        public static BehaviorTreeBuilder MoveToTarget(this BehaviorTreeBuilder builder, FlockingSeeker2D seeker, Func<Transform> findTarget, bool approachMode = true) {
            return builder
                .Do(()=>DoSetTarget(seeker, findTarget(), approachMode))
                .Do(seeker.WaitReachedTarget);
        }
        public static BehaviorTreeBuilder MoveToTarget(this BehaviorTreeBuilder builder, FlockingSeeker2D seeker, Vector3 target, bool approachMode = true) {
            return builder
                .Do(()=>DoSetTarget(seeker, target, approachMode))
                .Do(seeker.WaitReachedTarget);
        }
        public static BehaviorTreeBuilder MoveToTarget(this BehaviorTreeBuilder builder, FlockingSeeker2D seeker, Func<Vector3> findTarget, bool approachMode = true) {
            return builder
                .Do(()=>DoSetTarget(seeker, findTarget(), approachMode))
                .Do(seeker.WaitReachedTarget);
        }

        public static BehaviorTreeBuilder Tween(this BehaviorTreeBuilder builder, Func<Tween> tweener)
        {
            return builder.AddNode(new PerformTweenBTAction(tweener));
        }
        public static BehaviorTreeBuilder PerformWithCallback(this BehaviorTreeBuilder builder, Action<Action> callbackAction)
        {
            return builder.AddNode(new PerformAndWaitCallbackBTAction(callbackAction));
        }
        #endregion

        #region Task Functions
        private static TaskStatus ClearTarget(this FlockingSeeker2D seeker)
        {
            return seeker.DoSetTarget(null, approachMode: false);
        }
        private static TaskStatus DoSetTarget(this FlockingSeeker2D seeker, Transform target, bool approachMode = true) {
            if(approachMode)
                seeker.SetToApproachMode(0);
            else {
                seeker.StopApproachMode();
            }
            seeker.SetTarget(target);
            return TaskStatus.Success;
        }
        private static TaskStatus DoSetTarget(this FlockingSeeker2D seeker, Vector3 target, bool approachMode = true) {
            if(approachMode)
                seeker.SetToApproachMode(0);
            else {
                seeker.StopApproachMode();
            }
            seeker.SetTarget(target);
            return TaskStatus.Success;
        }
        public static TaskStatus WaitForCountdown(this Timer timer) {
            
            if (timer.CountdownOver)
            {
                timer.ClearAndStop();
                return TaskStatus.Success;
            }
            else
            {
                return TaskStatus.Continue;
            }
        }
        #endregion
    }
}
