using System.Threading.Tasks;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	public static class AnimationExtensions  {
		public static float GetCurrentAnimationLength(this Animator animator, int layerIndex = 0) {
			var clip = animator.GetCurrentAnimatorClipInfo(layerIndex);
			var state = animator.GetCurrentAnimatorStateInfo(layerIndex);
			float length = clip[0].clip.length / state.speed;
			return length;
		}
		public static float GetNextAnimationLength(this Animator animator, int layerIndex = 0) {
			var clip = animator.GetNextAnimatorClipInfo(layerIndex);
			var state = animator.GetNextAnimatorStateInfo(layerIndex);
			float length = clip[0].clip.length / state.speed;
			return length;
		}

		public static async Awaitable AnimateAsync(this Animator animator, string id)
		{
			int hash = Animator.StringToHash(id);
			Debug.AssertFormat(animator.HasState(0, hash), "No State found with id {0}", id);

			animator.Play(id);
			await Awaitable.NextFrameAsync();
			await Awaitable.NextFrameAsync();
			// var clip = animator.GetCurrentAnimatorClipInfo(0);
			var state = animator.GetCurrentAnimatorStateInfo(0);
			float length = animator.GetCurrentAnimatorClipInfo(0)[0].clip.length / state.speed;
			await Awaitable.WaitForSecondsAsync(length);
		}
		
	}
}