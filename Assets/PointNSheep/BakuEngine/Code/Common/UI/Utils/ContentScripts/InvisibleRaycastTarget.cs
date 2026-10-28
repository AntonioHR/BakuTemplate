using UnityEngine.UI;

namespace PointNSheep.BakuEngine.UI
{
	public class InvisibleRaycastTarget : Graphic
	{
		public override void SetMaterialDirty() { return; }
		public override void SetVerticesDirty() { return; }
    
		protected override void OnPopulateMesh(VertexHelper vh)
		{
			vh.Clear(); // Prevents any mesh generation/rendering
		}
	}

}