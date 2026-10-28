using System;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.ChoiceSelection
{
    //TODO Split into View and Controller
    public class ChoicePopup : PopupView
    {
        public ItemElsGroup group;
        private Action<IChoiceOption> callback;
        private bool applyOption;
        private CallbackContext context;

        public void PerformSelection(IChoiceOption[] options, CallbackContext context, Action<IChoiceOption> onOptionSelected, bool applyOption = true) {
            this.callback = onOptionSelected;
            this.applyOption = applyOption;
            this.context = context;
            group.SpawnItems(options);
            SetupElements();
        }
        private void SetupElements() {
            foreach (var el in group.Elements) {
                el.SetAction(new OptionSelectionTrigger()
                {
                    target =  (IChoiceOption)el.Item,
                    popup =  this
                });
            }
        }

        private void OnSelected(IChoiceOption choiceOption) {
            if (applyOption)
            {
                choiceOption.Apply(context, () =>
                {
                    callback.Invoke(choiceOption);
                    Close();
                });
            }
            else
            {
                callback.Invoke(choiceOption);
                Close();
            }
        }
    
        
        [Serializable]
        public class OptionSelectionTrigger : ITrigger {
            public ChoicePopup popup;
            public IChoiceOption target;
            public void Fire() {
                popup.OnSelected(target);
            }
        }
    }
}