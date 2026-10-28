

using UnityEngine;

namespace PointNSheep.BakuEngine.IdSets
{
    public class FromIdSetAttribute : PropertyAttribute {
        public string setId = null;
        public FromIdSetAttribute(string setId = null) {
            this.setId = setId;
        }
    }
}