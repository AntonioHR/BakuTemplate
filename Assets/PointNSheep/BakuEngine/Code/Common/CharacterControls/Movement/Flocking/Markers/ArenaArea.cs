using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
    [RequireComponent(typeof(Collider2D))]
    public class ArenaArea : MonoBehaviour
    {
        public enum AreaType { AvoidArea, DesiredArea, RequiredArea }
        

        public AreaType type;

        public Collider2D Collider { get; private set; }

        public MovementArena Arena { get; private set; }

        
        
        private void Awake()
        {
            Collider = GetComponent<Collider2D>();
            Arena = GetComponentInParent<MovementArena>();
            Arena.RegisterArea(this);
        }
    }
}