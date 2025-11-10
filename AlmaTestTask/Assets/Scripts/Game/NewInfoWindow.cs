using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System.Collections;

public class NewInfoWindow : BaseWindow
{
    [SerializeField] private Image _placeImage;
    [SerializeField] private TMP_InputField _placeName;
    [SerializeField] private TMP_InputField _placeDescription;
    [SerializeField] private TMP_Dropdown _placeType;
    [SerializeField] private TMP_Text _audioName;
    [SerializeField] private TMP_Text _windowTitle;
    [SerializeField] private TMP_Text _warningText;
    [SerializeField] private float _warningTime;

    private string _selectedImagePath;
    private string _selectedAudioPath;
    private string _originalImagePath;
    private string _originalAudioPath;
    private Sprite _loadedSprite;
    private AudioClip _loadedAudioClip;
    private Pin _currentPin;
    private bool _isSaved = false;
    private bool _isEditMode = false;
    private int _editPinIndex = -1;
    private bool _imageChanged = false;
    private bool _audioChanged = false;
    private WaitForSeconds _warningWait;
    private Coroutine _warningRoutine;

    private const string NEW_PIN_TEXT = "Новый пин";
    private const string EDITED_PIN_TEXT = "Редактируемый пин";

    public void SetCurrentPin(Pin pin)
    {
        _currentPin = pin;
        _isEditMode = false;
        _windowTitle.text = NEW_PIN_TEXT;
        ClearForm();
    }

    public void SetEditMode(int pinIndex, Pin pin, PinInfo pinInfo)
    {
        _currentPin = pin;
        _isEditMode = true;
        _editPinIndex = pinIndex;
        _windowTitle.text = EDITED_PIN_TEXT;
        SetEditData(pinInfo);
    }

    public override void Init()
    {
        base.Init();
        _warningWait = new(_warningTime);
        EnumDropdownHelper.PopulateDropdownFromEnum<PlaceType>(_placeType);
    }

    public void OnAddImageButton()
    {
        FilesManager.Instance.OpenImageFile(OnImageSelected);
    }

    public void OnAddAudioButton()
    {
        FilesManager.Instance.OpenAudioFile(OnAudioSelected);
    }

    public void OnSaveButton()
    {
        if (_isEditMode)
        {
            UpdateSelectedFiles();
        }
        else
        {
            SaveSelectedFiles();
        }
    }

    public override void OnClose()
    {
        if (!_isSaved && _currentPin != null && !_isEditMode)
        {
            _currentPin.DeletePin();
        }

        base.OnClose();
    }

    private void SetEditData(PinInfo pinInfo)
    {
        PinInfoData pinData = SavesManager.Instance.GetPinInfoData(_editPinIndex);

        if (pinData != null)
        {
            _placeName.text = pinData.placeName;
            _placeDescription.text = pinData.placeDescription;
            _placeType.value = (int)pinData.placeType;
            _originalImagePath = Path.Combine(Application.persistentDataPath, "UserFiles", pinData.spriteFileName);
            _originalAudioPath = Path.Combine(Application.persistentDataPath, "UserFiles", pinData.audioFileName);
            _selectedImagePath = _originalImagePath;
            _selectedAudioPath = _originalAudioPath;
            _loadedSprite = pinInfo.PlaceSprite;
            _loadedAudioClip = pinInfo.AudioClip;
            _placeImage.sprite = _loadedSprite;
            _placeImage.enabled = _loadedSprite != null;
            _audioName.text = Path.GetFileName(pinData.audioFileName);
            _imageChanged = false;
            _audioChanged = false;
        }
    }

    private void OnImageSelected(string imagePath)
    {
        if (string.IsNullOrEmpty(imagePath)) 
            return;

        _selectedImagePath = imagePath;
        _imageChanged = true;
        LoadAndDisplayImage(imagePath);
    }

    private void OnAudioSelected(string audioPath)
    {
        if (string.IsNullOrEmpty(audioPath)) 
            return;

        _selectedAudioPath = audioPath;
        _audioChanged = true;
        string fileName = Path.GetFileName(audioPath);
        _audioName.text = fileName;
    }

    private void LoadAndDisplayImage(string imagePath)
    {
        if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath)) 
            return;

        try
        {
            byte[] imageData = File.ReadAllBytes(imagePath);
            Texture2D texture = new Texture2D(2, 2);
            if (texture.LoadImage(imageData))
            {
                _loadedSprite = Sprite.Create(
                    texture,
                    new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f),
                    100f
                );
                _placeImage.sprite = _loadedSprite;
                _placeImage.enabled = true;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Ошибка загрузки изображения: {e.Message}");
        }
    }

    private void SaveSelectedFiles()
    {
        if (!ValidateInput()) 
            return;

        PinInfo pinInfo = CreatePinInfoFromInput();
        Vector3 position = _currentPin.transform.position;
        SavesManager.Instance.SavePinInfo(pinInfo, _selectedImagePath, _selectedAudioPath, position);
        int pinCount = SavesManager.Instance.PinCount;
        _currentPin?.SetSaveIndex(pinCount - 1);
        _isSaved = true;
        EventBus.OnPinSaved?.Invoke(_currentPin);
        Close();
    }

    private void UpdateSelectedFiles()
    {
        if (!ValidateInput()) 
            return;

        PinInfo pinInfo = CreatePinInfoFromInput();
        Vector3 position = _currentPin.transform.position;
        string imagePathToUse = _imageChanged ? _selectedImagePath : _originalImagePath;
        string audioPathToUse = _audioChanged ? _selectedAudioPath : _originalAudioPath;
        SavesManager.Instance.UpdatePinInfo(_editPinIndex, pinInfo, imagePathToUse, audioPathToUse, position, _imageChanged, _audioChanged);
        _isSaved = true;
        EventBus.OnPinSaved?.Invoke(_currentPin);
        Close();
    }

    private bool ValidateInput()
    {
        if (string.IsNullOrEmpty(_placeName.text))
        {
            SetWarning("Не заполнено название места!");
            return false;
        }

        if (string.IsNullOrEmpty(_selectedImagePath))
        {
            SetWarning("Не выбрано изображение!");
            return false;
        }

        int excludeIndex = _isEditMode ? _editPinIndex : -1;

        if (SavesManager.Instance.IsPlaceNameExists(_placeName.text, excludeIndex))
        {
            SetWarning("Пин с таким именем уже существует!");
            return false;
        }

        return true;
    }

    private void SetWarning(string warning)
    {
        _warningText.text = warning;

        if (_warningRoutine != null)
        {
            StopCoroutine(_warningRoutine);
        }

        _warningRoutine = StartCoroutine(ClearWarningRoutine());
    }

    private IEnumerator ClearWarningRoutine()
    {
        yield return _warningWait;
        _warningText.text = string.Empty;
    }

    private PinInfo CreatePinInfoFromInput()
    {
        return new PinInfo
        {
            PlaceName = _placeName.text,
            PlaceDescription = _placeDescription.text,
            PlaceType = (PlaceType)_placeType.value,
            PlaceSprite = _loadedSprite,
            AudioClip = _loadedAudioClip
        };
    }

    private void ClearForm()
    {
        _warningText.text = string.Empty;
        _placeName.text = string.Empty;
        _placeDescription.text = string.Empty;
        _placeType.value = 0;
        _placeImage.sprite = null;
        _placeImage.enabled = false;
        _selectedImagePath = string.Empty;
        _selectedAudioPath = string.Empty;
        _originalImagePath = string.Empty;
        _originalAudioPath = string.Empty;
        _loadedSprite = null;
        _loadedAudioClip = null;
        _imageChanged = false;
        _audioChanged = false;
    }
}