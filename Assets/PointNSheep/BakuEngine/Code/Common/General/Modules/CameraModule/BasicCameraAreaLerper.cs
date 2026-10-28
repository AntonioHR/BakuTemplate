using System;
using DG.Tweening;
using DG.Tweening.Core.Easing;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CameraModule
{
	[ExecuteInEditMode]
	public class BasicCameraAreaLerper : PositionLerper
	{
		public Vector2 pointA;
		public Vector2 pointB;
		private Collider2D _collider;
		private Vector2 _pointAWorld;
		private Vector2 _pointBWorld;
		private Vector2 _aToB;
		private CameraArea _owner;

		public Ease easing = Ease.Linear;

		private void Awake()
		{
			Initialize();
		}

		private void Initialize()
		{
			_collider = GetComponent<Collider2D>();
			_owner = GetComponent<CameraArea>();
			Refresh();
		}

		private void Refresh()
		{
			_pointAWorld = _collider.TransformLocalToWorld(pointA);
			_pointBWorld = _collider.TransformLocalToWorld(pointB);
			
			_aToB = _pointBWorld - _pointAWorld;
		}

		public override float GetLerp(Vector3 position)
		{
			var result =  MathExtensions.GetInverseLerpProjection(_pointAWorld, _pointBWorld, position);

			result = EaseManager.Evaluate(easing, null, result, 1, 0, 0);
			return result;
		}

		private void OnDrawGizmosSelected()
		{
			if(_owner == null)
				Initialize();
			
			if (_owner != null)
			{
				Refresh();
				Gizmos.DrawLine(_pointAWorld.To3D(0), _pointBWorld.To3D(0));
				Gizmos.color = Color.green;
				Gizmos.DrawSphere(_pointAWorld.To3D(0), .25f);
				Gizmos.DrawLine(_pointAWorld.To3D(0), _owner.MixTargetA.transform.position);
				
				Gizmos.color = Color.red;
				Gizmos.DrawSphere(_pointBWorld.To3D(0), .25f);
				Gizmos.DrawLine(_pointBWorld.To3D(0), _owner.MixTargetB.transform.position);
			}
		}
	}
}