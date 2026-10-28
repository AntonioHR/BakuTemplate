using System;
using DG.Tweening;
using PointNSheep.BakuEngine.UI.ItemPanel;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Events;

namespace PointNSheep.BakuEngine.Collectibles.UI
{
	public class ChapterCollectiblePanelElement : MonoBehaviour, IPanelElement<CollectibleItem>
	{
		[SerializeReference]
		public IToggle[] collectedToggles;
		public UnityEvent onCollected;

		private Observable<bool> _isCollected;
		
		private bool _wasSetup = false;
		public CollectibleItem Item { get; private set; }

		public void Refresh(CollectibleItem item)
		{
			Item = item;
			if (_isCollected.SetValue(item.IsCollected) || !_wasSetup)
			{
				collectedToggles.SetAllTo(item.IsCollected);
				_wasSetup = true;
			}
		}

		public void AnimateCollected()
		{
			onCollected.Invoke();
			var seq = DOTween.Sequence();

			
			seq.Join(transform.DOScale(Vector3.one * 1.75f, .5f).From());
			seq.Insert(.35f, transform.DOPunchRotation(Vector3.forward * 35, .25f, elasticity:.5f));
		}
	}
}