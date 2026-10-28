namespace PointNSheep.BakuEngine.CharacterControls
{
    public partial class FlockingSeeker2D
    {

        private class NoTargetState : FlockingSeeker2D.State
        {
            public override void OnTargetChanged()
            {
                ResetToFollow();
            }
        }
    }
}
