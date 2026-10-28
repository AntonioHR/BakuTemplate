using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.CombatStats.UI
{
	public class SimpleResourceBar : MonoBehaviour
	{
		[SerializeReference]
		private IResourceRef targetRef;
		[SerializeReference]
		public IScaler[] scalers;
		[SerializeReference]
		public IToggle[] reloadToggles;

		private IResource _target;

		private void Awake()
		{
			_target = targetRef.GetResource();
			_target.CurrentChanged += Refresh;
			_target.ReloadChanged += RefreshReload;
			Refresh(_target);
			RefreshReload(_target.IsReloading);

		}
		private void OnDestroy()
		{
			if(_target != null)
				_target.CurrentChanged -= Refresh;
		}

		private void Refresh(IResource obj)
		{
			foreach (var s in scalers)
			{
				s.Refresh(_target.Fill);
			}
		}
		private void RefreshReload(bool isReloading)
		{
			foreach (var r in reloadToggles)
			{
				r.SetOn(isReloading);
			}
		}
	}
}