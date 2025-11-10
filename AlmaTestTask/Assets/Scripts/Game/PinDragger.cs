using DG.Tweening;
using UnityEngine;

public class PinDragger : Singleton<PinDragger>
{
    [SerializeField] private float _pinScaleTime = 0.2f;
    [SerializeField] private float _pinScale = 0.7f;
    [SerializeField] private Camera _mainCamera;

    private Vector3 _dragOffset;
    private Pin _currentDraggedPin;
    private Vector3 _originalScale;

    private void Update()
    {
        HandleDragInput();
    }

    private void HandleDragInput()
    {
        if (_currentDraggedPin == null)
            return;

        _currentDraggedPin.transform.position = GetMouseWorldPosition() + _dragOffset;

        if (Input.GetMouseButtonUp(0))
        {
            StopDragging();
        }
    }

    public void StartDragging(Pin pin)
    {
        _currentDraggedPin = pin;
        _originalScale = pin.transform.localScale;
        _dragOffset = pin.transform.position - GetMouseWorldPosition();
        pin.transform.DOScale(_originalScale * _pinScale, _pinScaleTime).SetEase(Ease.OutBack);
        pin.HidePreInfo();
    }

    public void StopDragging()
    {
        if (_currentDraggedPin != null)
        {
            _currentDraggedPin.transform.DOScale(_originalScale, _pinScaleTime).SetEase(Ease.OutBack);
            Vector3 newPosition = _currentDraggedPin.transform.position;
            UpdatePinPositionInSave(_currentDraggedPin, newPosition);
            _currentDraggedPin.StopDragging();
            _currentDraggedPin = null;
        }
    }

    private Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePoint = Input.mousePosition;
        return _mainCamera.ScreenToWorldPoint(mousePoint);
    }

    private void UpdatePinPositionInSave(Pin pin, Vector3 newPosition)
    {
        int saveIndex = pin.SaveIndex;

        if (saveIndex >= 0)
        {
            SavesManager.Instance.UpdatePinPosition(saveIndex, newPosition);
        }
    }
}