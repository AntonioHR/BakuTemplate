using System.Linq;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Hittables
{
	public class ContinuousHitterToggles : ScriptFor<ContinuousHitter>
	{
		[SerializeReference]
		public IToggle[] toggles;

		public string requiredTag;

		private Observable<bool> _hasTouchesVar;

		protected override void OnInit()
		{
			Target.TouchesChanged += OnTouchesChanged;
			toggles.SetAllTo(false);
		}

		private void OnDestroy()
		{
			Target.TouchesChanged -= OnTouchesChanged;
		}

		private void OnTouchesChanged()
		{
			bool hasTouch = string.IsNullOrEmpty(requiredTag) ? 
				Target.InTouch.Any() : 
				Target.InTouch.Any(t => t.CompareTag(requiredTag));
			if (_hasTouchesVar.SetValue(hasTouch))
			{
				toggles.SetAllTo(hasTouch);
			}
		}
	}
}