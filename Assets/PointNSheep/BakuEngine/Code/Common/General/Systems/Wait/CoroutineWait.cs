using System;
using System.Collections;
using PointNSheep.BakuEngine.Core;
using UnityEngine;

namespace PointNSheep.BakuEngine.Wait
{
    public static class CoroutineWait
    {
        public static void ForSecondsThenDo(float time, Action callback, MonoBehaviour runner,
            bool unscaledTime = false)
        {
            runner.StartCoroutine(WaitThenDoCoroutine(time, callback, unscaledTime));
        }


        public static void OneFrameThenDo(Action callback, MonoBehaviour runner)
        {
            runner.StartCoroutine(WaitFrameThenDoCoroutine(callback));
        }
        public static void EndOfFrameThenDo(Action callback, MonoBehaviour runner)
        {
            runner.StartCoroutine(WaitEndOfFrameThenDoCoroutine(callback));
        }

        public static void UntilThenDo(Func<bool> condition, Action callback, MonoBehaviour runner)
        {
            runner.StartCoroutine(WaitUntilThenDoCoroutine(condition, callback));
        }

        private static IEnumerator WaitThenDoCoroutine(float time, Action action, bool unscaledTime = false)
        {
            if (unscaledTime)
                yield return new WaitForSecondsRealtime(time);
            else
                yield return new WaitForSeconds(time);
            action();
        }

        private static IEnumerator WaitFrameThenDoCoroutine(Action action)
        {
            yield return null;
            action();
        }
        private static IEnumerator WaitEndOfFrameThenDoCoroutine(Action action)
        {
            yield return new WaitForEndOfFrame();
            action();
        }

        private static IEnumerator WaitUntilThenDoCoroutine(Func<bool> condition, Action action)
        {
            yield return new WaitUntil(condition);
            action();
        }
    }
}