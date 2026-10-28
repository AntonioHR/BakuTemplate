namespace PointNSheep.BakuEngine.Input {
    public interface IComboInputReceiver {
        void TryReceiveComboInput(ComboInput input);
        // void OnDirectInput(InputAction.CallbackContext callbackContext);
    }
}
