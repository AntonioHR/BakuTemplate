using System.Linq;
using PointNSheep.BakuEngine.Interactables;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class WindAreaChecker : ObjectCheck<WindArea>
    {
        public float windPower = 1;
        public override void OnAwake()
        {
        }

        protected override void OnTriggered(WindArea hitter)
        {
        }

        public Vector2 GetWindVector()
        {
            return CalculateBaseWind() * windPower;
        }

        private Vector2 CalculateBaseWind()
        {
            var windAreas = InTouch.ToList();
            if (windAreas.Exists(a => a.mode == WindArea.Mode.WindCancel))
                return Vector2.zero;

            return windAreas.Any() 
                ? windAreas.Select(i => i.flowVec).Aggregate((v1, v2) => v1 + v2) 
                : Vector2.zero;
        }
    }
}