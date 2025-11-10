using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InfoWindow : BaseWindow
{
    [SerializeField] private Image _placeImage;
    [SerializeField] private TMP_Text _placeName;
    [SerializeField] private TMP_Text _placeDescription;
    [SerializeField] private TMP_Text _placeType;
    [SerializeField] private Button _playAudioButton;

    private AudioClip _audioClip;

    public void DisplayInfo(PinInfo pinInfo)
    {
        if (pinInfo != null)
        {
            _placeImage.sprite = pinInfo.PlaceSprite;
            _placeName.text = pinInfo.PlaceName;
            _placeDescription.text = pinInfo.PlaceDescription;
            _placeType.text = pinInfo.PlaceType.ToString();
            _audioClip = pinInfo.AudioClip;
            _placeImage.enabled = pinInfo.PlaceSprite != null;
            _playAudioButton.interactable = _audioClip != null;
        }
    }

    public void OnPlayAudioButton()
    {
        if (_audioClip != null)
        {
            AudioSource.PlayClipAtPoint(_audioClip, Camera.main.transform.position);
        }
    }
}