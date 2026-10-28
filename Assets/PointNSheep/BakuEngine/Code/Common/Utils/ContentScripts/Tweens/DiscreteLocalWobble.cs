using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

public class DiscreteLocalWobble : MonoBehaviour
{
	public enum Mode{MinusOneToOne, ZeroToOne}
	public Mode mode = Mode.MinusOneToOne;
	public Vector3 direction = new Vector3(0, 1, 0);
	public float period = 2;
	public float scale = 1;
	private Vector3 _basePosition;

	// Start is called before the first frame update
	void Start()
	{
		_basePosition = transform.localPosition;
	}

	private void Update()
	{
		//From 0 to period
		float t = Mathf.PingPong(Time.time, period)/period;
		var offset = mode switch
		{
			Mode.MinusOneToOne => MinusOneToOneOffset(t),
			Mode.ZeroToOne => ZeroToOneOffset(t),
			_ => throw new ArgumentOutOfRangeException()
		};

		transform.localPosition = _basePosition + direction * (scale * offset);
	}

	private float ZeroToOneOffset(float f)
	{
		return Mathf.Round(f);
	}

	private static int MinusOneToOneOffset(float t)
	{
		//From -1 to 1
		t = t * 2 - 1;
		//into discrete steps
		int offset = Mathf.RoundToInt(t);
		return offset;
	}
}