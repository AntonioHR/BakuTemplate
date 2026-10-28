using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Interactables
{
    public class ReverseCheckArea : MonoBehaviour
    {
        public event Action<Collider2D> entered;
        public event Action<Collider2D> left;

        private void OnTriggerEnter2D(Collider2D col)
        {
            entered?.Invoke(col);
        }
        private void OnTriggerExit2D(Collider2D col)
        {

            left?.Invoke(col);
        }
    }
}
