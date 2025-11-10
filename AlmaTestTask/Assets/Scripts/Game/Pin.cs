using UnityEngine;
using DG.Tweening;

public class Pin : InteractableObject
{
    [SerializeField] private PinPreInfo _pinPreInfo;

    private int _saveIndex = -1;
    private bool _isSaved;
    private bool _isBeingDragged;
    private bool _isShowingPreInfo;

    public int SaveIndex => _saveIndex;

    public void SetSaveIndex(int index)
    {
        _saveIndex = index;
        _isSaved = true;
    }

    public void StopShowingPreInfo()
    {
        _isShowingPreInfo = false; 
    }

    public override void OnLongPress(Vector3 pressPosition)
    {
        if (_isBeingDragged) 
            return;

        StartDragging();
    }

    public override void OnShortPress(Vector3 pressPosition)
    {
        if (_isBeingDragged) 
            return;

        if (_isSaved)
        {
            if (_isShowingPreInfo)
            {
                HidePreInfo();
            }
            else
            {
                ShowPreInfo();
            }
        }

        EventBus.OnPinClicked?.Invoke(this);
    }

    private void StartDragging()
    {
        _isBeingDragged = true;
        PinDragger.Instance.StartDragging(this);
    }

    public void StopDragging()
    {
        _isBeingDragged = false;
    }

    private void ShowPreInfo()
    {
        _pinPreInfo.transform.DOKill();
        _isShowingPreInfo = true;
        _pinPreInfo.transform.localScale = Vector3.zero;
        _pinPreInfo.gameObject.SetActive(true);
        _pinPreInfo.transform.DOScale(_pinPreInfo.Scale, _pinPreInfo.ScaleTime).SetEase(Ease.OutBack);
        PinInfo pinInfo = SavesManager.Instance.LoadPinInfo(_saveIndex);

        if (pinInfo != null)
        {
            _pinPreInfo.DisplayInfo(pinInfo, this);
        }
    }

    public void DeletePin()
    {
        if (_isSaved)
        {
            SavesManager.Instance.DeletePinInfo(_saveIndex);
        }

        EventBus.OnPinDeleted?.Invoke(this);
        Destroy(gameObject);
    }

    public void HidePreInfo()
    {
        if (_pinPreInfo.gameObject.activeSelf)
        {
            _pinPreInfo.transform.DOKill();
            _isShowingPreInfo = false;
            _pinPreInfo.transform.DOScale(Vector3.zero, _pinPreInfo.ScaleTime)
                .SetEase(Ease.InBack)
                .OnComplete(() => _pinPreInfo.gameObject.SetActive(false));
        }
    }
}