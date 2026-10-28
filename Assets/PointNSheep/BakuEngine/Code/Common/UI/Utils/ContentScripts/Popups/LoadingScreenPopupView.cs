using UnityEngine.UI;

namespace PointNSheep.BakuEngine.UI
{
    public class LoadingScreenPopupView : PopupView
    {
        public Image progressBar;
        public void SetProgress(float loadProgress)
        {
            if (progressBar != null)
                progressBar.fillAmount = loadProgress;
        }
    }
}