using System;
using Yarn.Unity;

namespace PointNSheep.Common.Dialogue
{
	public interface IDialogueBox
	{
		YarnTask Hide();
		void HideInstant();
	}
}