using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
	[DeclareFoldoutGroup("Import")]
	public class SpriteFlipbookByAimAngle : AngleControllableBehaviour
	{
		private SpriteRenderer _sr;
		public FlipBookAnimation[] flipbooks;
		public float angleOffset = 90;
		public float framesPerSecond = 2;
		
		private FlipBookAnimation _activeFlipbook;
		private int _flipBookLength;
		private Timer _timer;

		private void Awake() {
			_flipBookLength = flipbooks[0].sprites.Count;
			_sr = GetComponent<SpriteRenderer>();
			Debug.Assert(flipbooks.All(s=>s.sprites.Count == _flipBookLength));
			_timer = Timer.CreateAndStart();
			SetAngle(0);
		}
		private void Update() {
			RefreshAnimation();
		}


		public override void SetAngle(float value)
		{
			if (!enabled) return;
			_activeFlipbook = GetSetup(value);
			RefreshAnimation();
		}
		private void RefreshAnimation()
		{
			int sprite = Mathf.FloorToInt(_timer.ElapsedSeconds * framesPerSecond);
			//This is needed due to a rounding error in starting frames
			sprite = sprite < 0 ? 0 : sprite;
			sprite %= _flipBookLength;
			_sr.sprite = _activeFlipbook.sprites[sprite];
		}

		private FlipBookAnimation GetSetup(float value)
		{
			int index = Mathf.RoundToInt((value + angleOffset) / 360 * flipbooks.Length);
			if (index < 0)
				index = flipbooks.Length + (index % flipbooks.Length);
			return flipbooks[index % flipbooks.Length];
		}

		
		[Group("Import")]
		public List<Sprite> importSprites;
		[Group("Import")]
		[ShowInInspector]
		public int ImportFlipbooks => flipbooks.Length;
		[Group("Import")]
		[Button]
		private void Editor_Import() {
			RuntimeEditorUtils.SafeSaveUndo(gameObject, "Import Flipbook Sprites");
			
			Debug.Assert(importSprites.Count % ImportFlipbooks == 0);

			for (int i = 0; i < importSprites.Count; i++) {
				flipbooks[i % ImportFlipbooks].sprites.Add(importSprites[i]);
			}
			
			
		}
	}

}