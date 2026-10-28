using System;
using PointNSheep.BakuEngine.Guids;
using PointNSheep.BakuEngine.IdSets;
using PointNSheep.BakuEngine.Input;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using XNode;

namespace PointNSheep.BakuEngine.CharacterControls
{
    [RequireNode(typeof(PlayerActionRootNode))]
    [CreateAssetMenu(menuName ="BakuEngine/Actions/ActionGraph")]
    public class PlayerActionSetGraph : NodeGraph, IMultiIdSetSource
    {
        public PlayerActionRootNode info { get; private set; }

        [SerializeField] private string _id;

        public string Id => _id;


        #region Unity Messages
        private void OnEnable()
        {
            info = this.SetupStartingNode<PlayerActionRootNode>();
        }
        private void OnValidate()
        {
            //this.SetupStartingNode<PlayerActionRootNode>();
            this.TryGetAssetGUID(ref _id);
        }
        #endregion
        




        public class Connections
        {

            [System.Serializable]
            public class Action
            {
            }
            [System.Serializable]
            public class Result
            {
            }
            [System.Serializable]
            public class Trigger
            {
            }
            [System.Serializable]
            public class Condition
            {
            }
            [System.Serializable]
            public class Cost
            {
            }

            [System.Serializable]
            public class Property
            {
            }

            [System.Serializable]
            public class AttackBehaviour
            {
            }
        }

        public string[] GetIds(string setId) {
            switch (setId) {
                case ComboInputSet.ProviderId:
                    return info.comboInputSet.GetIds();
                default:
                    return Array.Empty<string>();
            }
        }
    }
}