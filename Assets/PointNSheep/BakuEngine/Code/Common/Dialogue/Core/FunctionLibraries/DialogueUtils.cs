using UnityEngine;
using Yarn.Unity;

namespace PointNSheep.Common.Dialogue
{
    public static class DialogueUtils
    {
        public static Transform SelfOrMouth(this Transform target)
        {
            var character = target.GetComponent<ISpeaker>();
            if (character != null && character.Mouth != null)
                target = character.Mouth;
            return target;
        }

        public static string VerifyDialogueNodeName(this string name)
        {
            if (string.IsNullOrEmpty(name))
                return name;

            if (!string.IsNullOrEmpty(name))
            {
                name = name.Replace('-', '_');
                if (char.IsNumber(name[0]))
                    name = "s" + name;
            }
            return name;
        }
        
        public static string WrapErrorWithYarnState(this string errorMsgBase, DialogueRunner dialogueRunner)
        {
            return !dialogueRunner.IsDialogueRunning
                ? errorMsgBase
                : $"Error During Node {dialogueRunner.Dialogue?.CurrentNode}: {errorMsgBase}";
        }

        public static bool TryGetFromComponentInObject<T>(this IDialogueObjectProvider provider, string id, out T result)
        {
            var obj = provider.GetDialogueObject(id);
            if (obj == null)
            {
                Debug.LogError($"Object {id} not found");
                result = default;
                return false;
            }
            
            result = obj.GetComponent<T>();
            
            if (result == null)
            {
                Debug.LogError($"Object {id} doesn't have {typeof(T)}");
                return false;
            }

            return true;
        }
    }
}
