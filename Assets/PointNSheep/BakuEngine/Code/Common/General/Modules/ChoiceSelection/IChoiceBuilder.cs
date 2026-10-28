using System.Collections.Generic;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.ChoiceSelection
{
    public interface IChoiceBuilder
    {
        public IEnumerable<IChoiceOption> BuildOptions(CallbackContext context);
    }
}