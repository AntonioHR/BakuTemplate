using UnityEngine;

namespace PointNSheep.BakuEngine.BakuVars
{
    public class OnConditionSetActive : ConditionListenerBase
    {
        public enum Target { Self, Children, Custom }
        public Target toggleTarget;
        public GameObject[] targets;

        protected override void OnIsDown(bool isFirstTime = false)
        {
            SetToggle(false);
        }

        protected override void OnIsUp(bool isFirstTime = false)
        {
            SetToggle(true);
        }

        private void SetToggle(bool value)
        {
            switch (toggleTarget)
            {
                case Target.Self:
                    gameObject.SetActive(value);
                    break;
                case Target.Children:
                    SetChildren(value);
                    break;
                case Target.Custom:
                    SetTargets(value);
                    break;
                default:
                    break;
            }
        }

        private void SetTargets(bool value)
        {
            foreach (var target in targets)
            {
                target.SetActive(value);
            }
        }

        private void SetChildren(bool value)
        {
            foreach (Transform child in transform)
            {
                child.gameObject.SetActive(value);
            }
        }


    }
}