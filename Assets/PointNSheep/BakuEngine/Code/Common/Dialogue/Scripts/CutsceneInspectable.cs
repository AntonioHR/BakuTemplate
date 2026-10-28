using System;
using System.Collections;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.ObjectInspection;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Dialogue;
using UnityEngine;
using UnityEngine.Events;

namespace PointNSheep
{
    public class CutsceneInspectable: Inspectable
    {
        
        //Inspector Variables
        [SerializeField] private bool repeatable = true;
        public string node;
        public UnityEvent ChatStartedEvent;
        public UnityEvent ChatFinishedEvent;
        private Action callback;
        private CutsceneRunner _runner;

        //Unity Messages
        private void OnValidate()
        {
            node = node.VerifyDialogueNodeName();
        }

        protected override void OnAwake()
        {
            
        }

        //Overrides
        protected override async Awaitable<bool> RunInspect()
        {
            try
            {
                var chat = _runner.StartNodeAsCutscene(node);
                ChatStartedEvent?.Invoke();
                await chat;
                ChatFinishedEvent?.Invoke();
                return true;
            }
            catch (Exception e)
            {
                PnSDebugging.LogError($"Error while running Dialogue{node}", category:"Dialogue");
                Console.WriteLine(e);
                return false;
            }
        }
    }
}