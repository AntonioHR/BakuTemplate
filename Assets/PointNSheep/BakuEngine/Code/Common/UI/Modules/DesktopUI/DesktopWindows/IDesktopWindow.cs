using UnityEngine;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	public interface IDesktopWindow
	{
		public void Close();
		public T GetComponent<T>() where T : Component;
	}
	public interface IDesktopDialogBox
	{
		public T GetComponent<T>() where T : Component;
	}
}