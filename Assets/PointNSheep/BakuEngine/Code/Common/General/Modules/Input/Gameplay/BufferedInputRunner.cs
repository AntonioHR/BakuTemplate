using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PointNSheep.BakuEngine.Input
{
    //[RequireComponent(typeof(IInputReceiver))]
    public class BufferedInputRunner : MonoBehaviour
    {
        // public InputActionReference[] directActions;
        public InputActionReference moveDirectionInput;
        public ComboInputSet comboInputSet;

        public IComboInputReceiver player;
        
        public float pauseIntervalMin = .5f;
        public float pauseIntervalMax = 1f;
        public float inputQueueMaxTime = .3f;



        private List<ComboInput> inputBuffer;
        private Dictionary<string, ComboInput> holdCommands;


        private Timer pauseTimer;
        private Dictionary<InputAction, string> actionsTable;
        private bool consumedAny;

        public bool hasPauseTime => 
            pauseTimer.ElapsedSeconds > pauseIntervalMin &&
            pauseTimer.ElapsedSeconds < pauseIntervalMax;

        #region Unity Messages
        private void Start()
        {
            inputBuffer = new List<ComboInput>();
            holdCommands = new Dictionary<string, ComboInput>();
            pauseTimer = Timer.CreateWithInfiniteElapsed();
            player = GetComponent<IComboInputReceiver>();


            actionsTable = comboInputSet.entries.ToDictionary(e => e.inputAction.action, e => e.id);


            foreach (var action in actionsTable.Keys)
            {
                RegisterAction(action);
            }
            // foreach (var action in directActions)
            // {
            //     RegisterDirectAction(action);
            // }
        }


        public bool IsHeld(string value)
        {
            return holdCommands.ContainsKey(value);
        }
        public void ClearBuffer()
        {
            if(inputBuffer != null)
                inputBuffer.Clear();
        }

        private void OnDestroy()
        {
            foreach (var action in actionsTable.Keys)
            {
                UnregisterAction(action);
            }
            // foreach (var action in directActions)
            // {
            //     UnregisterDirectAction(action);
            // }
        }

        private void Update()
        {
            inputBuffer.RemoveAll(i=>i.inputTime.ElapsedSeconds > inputQueueMaxTime);
            RefreshHoldEvents();
            TrySendInput();
        }
        #endregion
        #region Input Callbacks
        private void OnActionInput(UnityEngine.InputSystem.InputAction.CallbackContext obj)
        {
            if (!enabled)
                return;

            if(obj.performed)
                OnInputPerform(actionsTable[obj.action]);

            if (obj.canceled)
                OnInputCancel(actionsTable[obj.action]);
        }
        #endregion

        public void RefreshHoldEvents()
        {
            foreach (var kvp in actionsTable)
            {
                InputAction action = kvp.Key;
                string command = kvp.Value;
                if(action.IsPressed())
                {
                    if(!holdCommands.ContainsKey(command))
                    {
                        holdCommands.Add(command, new ComboInput(command, InputMode.Hold, ReadDirection()));
                    } else
                    {
                        holdCommands[command].direction = ReadDirection();
                    }
                } else
                {
                    holdCommands.Remove(command);
                }
            }
        }


        // private void OnDirectActionInput(InputAction.CallbackContext obj)
        // {
        //     player.OnDirectInput(obj);
        // }

        private void OnInputPerform(string command)
        {
            InputMode mode = hasPauseTime ? InputMode.WaitAndPress : InputMode.Press;
            //Debug.LogFormat("Input Pause: {0} \n Has Pause: {1}", pauseTimer.ElapsedSeconds, hasPauseTime);
            var held = holdCommands.Keys.ToArray();
            inputBuffer.Add(new ComboInput(command, mode, ReadDirection(), held));
        }

        private void OnInputCancel(string command)
        {
            var held = holdCommands.Keys.ToArray();
            inputBuffer.Add(new ComboInput(command, InputMode.Release, ReadDirection(), held));
        }


        private Vector2 ReadDirection()
        {
            return moveDirectionInput.action.ReadValue<Vector2>();
        }
        

        private void TrySendInput()
        {
            consumedAny = false;
            for (int i = 0; i < inputBuffer.Count; i++)
            {
                player.TryReceiveComboInput(inputBuffer[i]);
                if(consumedAny)
                    return;
            }
            foreach (var hold in holdCommands.Values)
            {
                player.TryReceiveComboInput(hold);
                if (consumedAny)
                    return;
            }
        }

        public void ConsumeInput(ComboInput input)
        {
            consumedAny = true;
            int index = inputBuffer.IndexOf(input);
            inputBuffer.RemoveRange(0, index + 1);
        }

        public void OnActionKeyframe()
        {
            pauseTimer.Restart();
        }


        private void UnregisterAction(InputAction action)
        {
            action.performed -= OnActionInput;
            action.canceled -= OnActionInput;
        }

        private void RegisterAction(InputAction action)
        {
            action.performed += OnActionInput;
            action.canceled += OnActionInput;
        }
        //
        // private void RegisterDirectAction(InputActionReference actionRef)
        // {
        //     actionRef.action.Enable();
        //     actionRef.action.performed += OnDirectActionInput;
        // }
        // private void UnregisterDirectAction(InputActionReference actionRef)
        // {
        //     actionRef.action.performed -= OnDirectActionInput;
        // }

    }

}