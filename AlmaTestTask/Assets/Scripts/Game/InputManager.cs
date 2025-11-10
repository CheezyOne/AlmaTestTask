using UnityEngine;

public class InputManager : MonoBehaviour
{
    [SerializeField] private Camera _mainCamera;

    private InteractableObject _currentInteractableObject;
    private float _pressStartTime;
    private bool _isPressing;
    private Vector3 _pressStartPosition;
    private Vector3 _raycastPosition;

    private void Update()
    {
        if (WindowsManager.Instance.IsAnyOpened())
            return;

        if (Input.GetMouseButtonDown(0))
        {
            OnInputStarted();
        }
        else if (Input.GetMouseButton(0))
        {
            OnInputHeld();
        }
        else if (Input.GetMouseButtonUp(0))
        {
            OnInputEnded();
        }
    }

    private void OnInputStarted()
    {
        Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.transform.TryGetComponent(out InteractableObject interactable))
            {
                _raycastPosition = hit.point;
                _currentInteractableObject = interactable;
                _pressStartTime = Time.time;
                _isPressing = true;
                _pressStartPosition = Input.mousePosition;
            }
        }
    }

    private void OnInputHeld()
    {
        if (!_isPressing || _currentInteractableObject == null) 
            return;

        float cursorMovement = Vector3.Distance(_pressStartPosition, Input.mousePosition);

        if (cursorMovement > _currentInteractableObject.MaxCursorMovement)
        {
            ResetInteraction();
            return;
        }

        float pressDuration = Time.time - _pressStartTime;

        if (pressDuration >= _currentInteractableObject.LongPressDuration)
        {
            _currentInteractableObject.OnLongPress(_raycastPosition);
            _isPressing = false;
        }
    }

    private void OnInputEnded()
    {
        if (!_isPressing || _currentInteractableObject == null) 
            return;

        float pressDuration = Time.time - _pressStartTime;

        if (pressDuration < _currentInteractableObject.LongPressDuration)
        {
            _currentInteractableObject.OnShortPress(_raycastPosition);
        }

        ResetInteraction();
    }

    private void ResetInteraction()
    {
        _currentInteractableObject = null;
        _isPressing = false;
        _pressStartTime = 0f;
    }
}