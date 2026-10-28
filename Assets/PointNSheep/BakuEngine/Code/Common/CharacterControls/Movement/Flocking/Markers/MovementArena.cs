using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class MovementArena : MonoBehaviour
    {
        public ArenaArea DesiredArea => areas.ContainsKey(ArenaArea.AreaType.DesiredArea) ?  areas[ArenaArea.AreaType.DesiredArea].FirstOrDefault() : null;
        public ArenaArea RequiredArea => areas.ContainsKey(ArenaArea.AreaType.RequiredArea) ?  areas[ArenaArea.AreaType.RequiredArea].FirstOrDefault() : null;
        
        
        private Dictionary<ArenaArea.AreaType, List<ArenaArea>> areas = new Dictionary<ArenaArea.AreaType, List<ArenaArea>>();
        
        
        public void RegisterArea(ArenaArea area)
        {
            if(!areas.ContainsKey(area.type))
                areas.Add(area.type, new List<ArenaArea>());
            areas[area.type].Add(area);
        }
    }
}