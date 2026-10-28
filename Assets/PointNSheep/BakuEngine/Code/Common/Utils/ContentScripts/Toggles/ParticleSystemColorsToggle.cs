using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	public class ParticleSystemColorsToggle : BakuToggleBase
	{
		public bool includeChildren = false;
		public ParticleSystem[] extraTargets;
		public bool multiplyByBase = true;
		public Color targetUp = Color.white;
		public Color targetDown = Color.black;
		
		
		private Color[] _baseColors;
		private ParticleSystem[] _foundTargets;

		private IEnumerable<ParticleSystem> Targets => _foundTargets.Concat(extraTargets);

		protected override void Init(bool state)
		{
			if (includeChildren)
			{
				_foundTargets = GetComponentsInChildren<ParticleSystem>();
			}
			else
			{
				_foundTargets = GetComponents<ParticleSystem>();
			}
			_baseColors = Targets.Select(t=>t.main.startColor.color).ToArray();
		}
		
		protected override void Refresh(bool value)
		{
			int i = 0;
			foreach (var ps in Targets)
			{
				var main = ps.main;
				main.startColor = GetTarget(value, i);
			}
		}

		private Color GetTarget(bool value, int index)
		{
			if(multiplyByBase)
				return _baseColors[index] * (value ? targetUp : targetDown);
			else
				return value ? targetUp : targetDown;
		}
	}
}