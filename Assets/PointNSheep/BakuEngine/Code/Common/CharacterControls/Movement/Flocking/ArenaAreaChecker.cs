using PointNSheep.BakuEngine.Interactables;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class ArenaAreaChecker : ObjectCheck<ArenaArea>
    {
        public MovementArena Arena { get; private set; }
        public override void OnAwake()
        {
            
        }

        protected override void OnTriggered(ArenaArea hitter)
        {
            //Refresh Arena when you touch your first area. This is not a very elegant way to get the arena, but seems like the best generic way to do it without a global reference 
            Arena ??= hitter.Arena;
        }
    }
}