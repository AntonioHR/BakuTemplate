using Unity.Cinemachine;
using UnityEngine;

namespace PointNSheep.Common.Dialogue
{
    [RequireComponent(typeof(CinemachineTargetGroup))]
    public class CinemachineCharactersGroup : MonoBehaviour
    {
        public string[] charIds;
        public float weight = 1;
        public float radius = 5;
        private CinemachineTargetGroup _group;
        private IDialogueCharacterProvider _dialogueCharacterProvider;

        
        private void Start()
        {
            _group = GetComponent<CinemachineTargetGroup>();

            foreach (var id in charIds)
            {
                var target = _dialogueCharacterProvider.GetCharacter(id);

                _group.AddMember(target.transform, weight, radius);
            }
        }
    }
}