using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PinPreInfo : MonoBehaviour
{
    [SerializeField] private Image _placeImage;
    [SerializeField] private TMP_Text _placeName;
    [SerializeField] private TMP_Text _placeType;
    [SerializeField] private InfoWindow _infoWindowPrefab;
    [SerializeField] private NewInfoWindow _editWindowPrefab;
    [SerializeField] private float _scaleTime = 0.2f;
    [SerializeField] private float _scale = 0.01f;

    private Pin _currentPin;

    public float ScaleTime => _scaleTime;
    public float Scale => _scale;

    public void DisplayInfo(PinInfo pinInfo, Pin pin)
    {
        _currentPin = pin;

        if (pinInfo != null)
        {
            _placeImage.sprite = pinInfo.PlaceSprite;
            _placeName.text = pinInfo.PlaceName;
            _placeType.text = pinInfo.PlaceType.ToString();
            _placeImage.enabled = pinInfo.PlaceSprite != null;
        }
    }

    public void OnReadMoreButton()
    {
        InfoWindow infoWindow = WindowsManager.Instance.OpenWindow(_infoWindowPrefab);

        if (_currentPin != null)
        {
            SavesManager.Instance.LoadPinInfoAsync(_currentPin.SaveIndex, (pinInfo) => {
                if (pinInfo != null)
                {
                    infoWindow.DisplayInfo(pinInfo);
                }
            });
        }

        Hide();
    }

    public void OnEditButton()
    {
        if (_currentPin != null)
        {
            NewInfoWindow editWindow = WindowsManager.Instance.OpenWindow(_editWindowPrefab);

            SavesManager.Instance.LoadPinInfoAsync(_currentPin.SaveIndex, (pinInfo) => {
                {
                    editWindow.SetEditMode(_currentPin.SaveIndex, _currentPin, pinInfo);
                }
            });
        }

        Hide();
    }

    public void OnDeleteButton()
    {
        if (_currentPin != null)
        {
            _currentPin.DeletePin();
        }

        Hide();
    }

    public void Hide()
    {
        _currentPin.StopShowingPreInfo();
        transform.DOScale(Vector3.zero, _scaleTime).SetEase(Ease.InBack).OnComplete(() => gameObject.SetActive(false));
    }
}