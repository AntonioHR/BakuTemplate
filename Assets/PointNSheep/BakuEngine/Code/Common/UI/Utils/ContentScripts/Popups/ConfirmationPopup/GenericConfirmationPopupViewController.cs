using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Localization;

namespace PointNSheep.BakuEngine.UI
{
    public class GenericConfirmationPopupViewController : PopupViewViewController<GenericConfirmationPopupView>
    {
        private Action<bool> _resultCallback;

        public void Show(string title, string content = null, Action<bool> result = null,
            bool highlightConfirmButton = false)
        {
            Show(new ConfirmationTextPreset(title, content),
                result, highlightConfirmButton);
        }
        public void Show(LocalizedMessage message, Action<bool> resultCallback = null,
            bool highlightConfirmButton = false)
        {
            Show(new ConfirmationTextPreset(
                    message.title.GetLocalizedString(),
                    message.content.GetLocalizedString()),
                resultCallback, highlightConfirmButton);
        }
        public void Show(ConfirmationTextPreset preset, Action<bool> result = null,
            bool highlightConfirmButton = false)
        {
            this._resultCallback = result;
            View.OnResult += FireCallback;
            View.Show(preset, highlightConfirmButton);
        }        
        public void Show(LocalizedConfirmationTextPreset preset, Action<bool> result = null,
            bool highlightConfirmButton = false)
        {
            this._resultCallback = result;
            View.OnResult += FireCallback;
            View.Show(preset.ToConfirmationTextPreset(), highlightConfirmButton);
        }

        public Task<bool> ShowAsync(LocalizedConfirmationTextPreset viewDeleteConfirmationText, bool highlightConfirmButton = false)
        {
            return ShowAsync(viewDeleteConfirmationText.ToConfirmationTextPreset(), highlightConfirmButton);
        }
        public Task<bool> ShowAsync(LocalizedMessage message, bool highlightConfirmButton = false)
        {
            return ShowAsync(
                new ConfirmationTextPreset(
                    message.title.GetLocalizedString(),
                    message.content.GetLocalizedString()), 
                highlightConfirmButton);
        }
        public async Task<bool> ShowAsync(ConfirmationTextPreset preset, bool highlightConfirmButton = false)
        {
            var acs = new AwaitableCompletionSource<bool>();
            Show(preset, (b) => acs.SetResult(b), highlightConfirmButton);

            var result = await acs.Awaitable;

            return result;
        }
        
        private void FireCallback(ConfirmationResult confirmationResult)
        {
            var temp = _resultCallback;
            _resultCallback = null;
            switch (confirmationResult)
            {
                case ConfirmationResult.Confirm:
                    temp?.Invoke(true);
                    break;
                case ConfirmationResult.Cancel:
                    temp?.Invoke(false);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(confirmationResult), confirmationResult, null);
            }
        }

        private ConfirmationTextPreset BuildPreset(string title, string content = null)
        {
            return new ConfirmationTextPreset()
            {
                title = title,
                content = content,
                ok = null,
                cancel = null,
            };
        }
    }
}