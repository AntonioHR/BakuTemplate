using PointNSheep.BakuEngine.Combat.CombatStats;

namespace PointNSheep.BakuEngine.Collectibles
{
	public interface IDroppable
	{
		public void HideAsDroppableInside(Health target);
		public void Drop();
	}
}