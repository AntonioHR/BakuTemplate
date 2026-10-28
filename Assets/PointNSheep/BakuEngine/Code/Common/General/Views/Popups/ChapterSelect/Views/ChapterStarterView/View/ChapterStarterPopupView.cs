using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.UI;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Views.ChapterSelect.ChapterStarterView
{
	public class ChapterStarterPopupView : PopupView
	{
		[SerializeField] private ChapterStarterElementView elementViewPrefab;
		[SerializeField] private Transform chapterElsContainer;

		[Inject]
		private IInstantiator _instantiator;

		private List<ChapterData> _viewModels;
		
		private List<ChapterStarterElementView> _instances = new List<ChapterStarterElementView>();

		public void Setup(List<ChapterData> viewModels)
		{
			this._viewModels = viewModels;
		}

		protected override void Start()
		{
			base.Start();
			Debug.Log("ChapterSelectView Started");
			SpawnElements();
		}


		public void Rebuild()
		{
			ClearElements();
			SpawnElements();
		}

		private void ClearElements()
		{
			foreach (var i in _instances)
			{
				Destroy(i.gameObject);
			}
		}

		private void SpawnElements()
		{
			foreach (var chapter in _viewModels.Where(vm=>vm.Unlocked))
			{
				var element = _instantiator.InstantiatePrefabForComponent<ChapterStarterElementView>(elementViewPrefab, chapterElsContainer);
				element.Setup(chapter);
				_instances.Add(element);
			}
		}
	}
}