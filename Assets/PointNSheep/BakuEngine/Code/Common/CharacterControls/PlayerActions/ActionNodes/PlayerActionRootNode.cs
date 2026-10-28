using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Input;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using XNode;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class PlayerActionRootNode : Node
    {
        [Output] public PlayerActionSetGraph.Connections.Action next;

        [Required]
        public ComboInputSet comboInputSet;


        public PlayerActionNodeBase[] Options { get; private set; }

        public override object GetValue(NodePort port) => null;

        protected override void Init()
        {
            Options = BuildOptions();
        }

        private PlayerActionNodeBase[] BuildOptions()
        {
            return this.GetOutputsArray<PlayerActionNodeBase>(nameof(next));
        }

    }
}