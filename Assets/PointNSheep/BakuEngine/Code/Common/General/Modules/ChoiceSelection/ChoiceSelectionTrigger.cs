using System;
using System.Linq;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.BakuEngine.Utils.ContextTriggers;
using UnityEngine;

namespace PointNSheep.BakuEngine.ChoiceSelection
{
    public class ChoiceSelectionTrigger : ContextCallbackTrigger
    {
        public const string BlackboardVarId = "selection_options";
        
        [SerializeReference] private IChoiceBuilder[] optionBuilders;
        public override void Fire(CallbackContext context, Action callback)
        {
            var popup = PopupUtils.SpawnSimplePopup<ChoicePopup>();
            IChoiceOption[] options = GetOrBuildOptions(context);
            popup.Closed += OnCancel;

            popup.PerformSelection(options, context,
                OnSelected, applyOption: true);


            void OnSelected(IChoiceOption option)
            {
                popup.Closed -= OnCancel;
                context.SourceBlackboard["completed"] = true;
                callback.Invoke();
            }
            
            void OnCancel(PopupCloseParameters popupCloseParameters)
            {
                callback.Invoke();
            }
        }

        private IChoiceOption[] GetOrBuildOptions(CallbackContext context)
        {
            if (context.SourceBlackboard.ContainsKey(BlackboardVarId))
            {
                return context.SourceBlackboard.Get<IChoiceOption[]>(BlackboardVarId);
            }
            else
            {
                var options = optionBuilders.SelectMany(b => b.BuildOptions(context)).ToArray();
                context.SourceBlackboard[BlackboardVarId] = options;
                return options;

            }
        }
    }
}