using UnityEngine;

public class Map : InteractableObject
{
    [SerializeField] private Pin _pin;
    [SerializeField] private NewInfoWindow _newInfoWindow;

    public override void OnLongPress(Vector3 pressPosition)
    {
        SpawnPin(pressPosition);
    }

    public override void OnShortPress(Vector3 pressPosition)
    {
        SpawnPin(pressPosition);
    }

    private void SpawnPin(Vector3 position)
    {
        Pin newPin = Instantiate(_pin, position, _pin.transform.rotation);
        NewInfoWindow newInfoManager = WindowsManager.Instance.OpenWindow(_newInfoWindow);
        newInfoManager.SetCurrentPin(newPin);
        EventBus.OnPinCreated?.Invoke(newPin);
    }

    public void CreatePinAtPosition(Vector3 position, int saveIndex)
    {
        Pin newPin = Instantiate(_pin, position, _pin.transform.rotation);
        newPin.SetSaveIndex(saveIndex);
    }
}