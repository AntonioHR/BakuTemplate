using System;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.TimeManipulation;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Fadeout
{
    
    [ProjectService]
    public class FadeOutOverlayService : BakuService<FadeOutOverlayConfigs>
    {
        private readonly PopupSpawnService _popupSpawnService;
        private readonly PauseService _pauseService;
        private Count _pauseCount;
        private FadeOutOverlayPopupView _popupViewInstance;

        public FadeOutOverlayService(FadeOutOverlayConfigs configs, PopupSpawnService popupSpawnService, PauseService pauseService) : base(configs)
        {
            this._popupSpawnService = popupSpawnService;
            _pauseService = pauseService;
        }

        public event Action TransitionOver;

        public bool IsShown { get; private set; }
        public bool IsInTransition { get; private set; }

        [Inject]
        private void Initialize()
        {
            _popupViewInstance = _popupSpawnService.SpawnSimplePopupView<FadeOutOverlayPopupView>();
        }

        public async Awaitable ShowOverlayAsync(float? durationOverride = null, bool pause = true)
        {
            var acs = new AwaitableCompletionSource();
            ShowOverlay(acs.SetResult, durationOverride, pause);
            await acs.Awaitable;
        }

        public void ShowOverlayInstant() => ShowOverlay(durationOverride: 0, pause: false);
        public void ShowOverlay(Action callback= null, float? durationOverride = null, bool pause = true)
        {
            PnSDebugging.Assert(!IsShown && !IsInTransition, "Tried to show fade out overlay, but it is already shown or animating");
            if (pause)
            {
                BumpPause();
            }
            
            Debug.LogFormat("Fade Out - Active");
            IsShown = true;
            IsInTransition = true;
            Configs.fadeOutActiveFlag.Raise();
            
            if (durationOverride <= 0)
            {
                _popupViewInstance.FadeInInstantly();
                OnShown();
            }
            else
            {
                _popupViewInstance.FadeIn(OnShown, durationOverride);
            }

            void OnShown()
            {
                IsInTransition = false;
                callback.InvokeWithErrorLog();
                TransitionOver?.Invoke();
            }
        }
        
        public async Awaitable HideOverlayAsync(float? durationOverride = null, bool pause = true)
        {
            var acs = new AwaitableCompletionSource();
            HideOverlay(acs.SetResult, durationOverride);
            await acs.Awaitable;
        }
        public void HideOverlayInstant() => HideOverlay(durationOverride: 0);
        public void HideOverlay(Action callback = null, float? durationOverride = null)
        {
            PnSDebugging.Assert(IsShown && !IsInTransition, "Tried to hide fade out overlay, but it is already hidden or animating");
            IsShown = false;
            IsInTransition = true;

            if (durationOverride <= 0)
            {
                _popupViewInstance.FadeOutInstantly();
                OnHidden();
            }
            else
            {
                _popupViewInstance.FadeOut(OnHidden, durationOverride);
            }


            void OnHidden()
            {
                if (_pauseCount.HasAny)
                {
                    LowerPause();
                }
                IsInTransition = false;
                Debug.LogFormat("Fade Out - Inactive");
                Configs.fadeOutActiveFlag.Lower();
                callback.InvokeWithErrorLog();
                TransitionOver?.Invoke();
            }
        }


        private void BumpPause()
        {
            _pauseCount.CountUp();
            _pauseService.AddPauseDisable();
        }
        private void LowerPause()
        {
            _pauseCount.CountDown();
            _pauseService.RemovePauseDisable();
        }
    }
}