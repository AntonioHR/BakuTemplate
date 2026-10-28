using System;
using UnityEngine;
using System.Linq;
using System.Threading.Tasks;
using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Common;
using TriInspector;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using PointNSheep.BakuEngine.Core;
using UnityEngine.InputSystem.Users;
using UnityEngine.Localization.Settings;
using Zenject;
using Object = UnityEngine.Object;


namespace PointNSheep.BakuEngine.Input
{
    public class InputUserService
    {
        //Events
        //Private Variables - Created
        private readonly GroupRoot _groupRoot;
        private readonly InputServiceConfigs _configs;

        public InputUserService(InputServiceConfigs configs, GroupRoot groupRoot)
        {
            _configs = configs;
            _groupRoot = groupRoot;
        }
        public InputUser User { get; private set; }

        [Inject]
        public void Initialize()
        {
            User = InputUser.CreateUserWithoutPairedDevices();
            User.AssociateActionsWithUser(_configs.playerInputAsset);
        }

        public void PairDevice(InputDevice device)
        {
            if (User.pairedDevices.Contains(device))
                return;

            InputUser.PerformPairingWithDevice(device, User);
        }

        public void SetControlScheme(InputControlScheme scheme)
        {
            User.ActivateControlScheme(scheme);
        }
    }
}
