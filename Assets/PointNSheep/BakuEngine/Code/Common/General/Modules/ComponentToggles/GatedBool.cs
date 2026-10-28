namespace PointNSheep.BakuEngine.ComponentToggles
{
	public class GatedBool
	{ 
		public bool BaseValue { get; set; }
		public BlockGate BlockGate { get; } = new BlockGate();

		public bool Value => BaseValue && BlockGate.IsFree;
	}
}