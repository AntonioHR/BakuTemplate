using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace PointNSheep.BakuEngine.Utils
{
	public class SimpleSpriteNotificationSpawn : MonoBehaviour
	{
		public Ease moveEase = Ease.OutSine;
		public Vector3 move = Vector3.up;
		public float moveDuration = .4f;
		public float fadeDuration = .4f;
		public float fadeDelay = .2f;
		public UnityEvent onPickup;

		private Vector3 _startPos;
		private readonly Queue<Sprite> _itemQueue = new Queue<Sprite>();
		private SpriteRenderer _spriteRenderer;        
		private bool _runningAnimation;


		private void Start()
		{
			_spriteRenderer = GetComponent<SpriteRenderer>();
			_spriteRenderer.enabled = false;
			_startPos = transform.localPosition;
		}

		public void Show(Sprite item)
		{
			onPickup.Invoke();
			_itemQueue.Enqueue(item);
			CheckForNext();
		}
		private void CheckForNext()
		{
			if(_itemQueue.Count == 0 || _runningAnimation)
				return;

			var item = _itemQueue.Dequeue();
            
			_spriteRenderer.enabled = true;
			_spriteRenderer.color = _spriteRenderer.color.WithAlpha(1);
			_spriteRenderer.sprite = item;
			transform.localPosition = _startPos;
			var seq = DOTween.Sequence();
			seq.Join(transform.DOLocalMove(move, moveDuration).SetRelative().SetEase(moveEase));
			seq.Insert(fadeDelay, _spriteRenderer.DOFade(0, fadeDuration));

			_runningAnimation = true;
			seq.AppendCallback(Finished);
		}
		private void Finished()
		{
			_spriteRenderer.enabled = false;
			_runningAnimation = false;
			CheckForNext();
		}
	}
	
}