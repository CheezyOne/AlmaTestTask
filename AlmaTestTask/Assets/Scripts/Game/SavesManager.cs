using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using System.Threading.Tasks;
using System.Collections.Concurrent;

[System.Serializable]
public class PinInfoData
{
    public string spriteFileName;
    public string placeName;
    public string placeDescription;
    public PlaceType placeType;
    public string audioFileName;
    public float positionX;
    public float positionY;
    public float positionZ;
}

public class SavesManager : Singleton<SavesManager>
{
    [SerializeField] private Map _map;

    private List<PinInfoData> pinInfos = new();
    private string dataFilePath;
    private string userFilesDirectory;
    private Dictionary<int, PinInfo> _loadedPinInfos = new();
    private HashSet<string> _placeNames = new HashSet<string>();

    private bool _isSaving;
    private bool _needsSave;
    private ConcurrentDictionary<string, Sprite> _spriteCache = new ConcurrentDictionary<string, Sprite>();

    public int PinCount => pinInfos.Count;

    protected override void Awake()
    {
        base.Awake();
        Initialize();
    }

    private void Initialize()
    {
        userFilesDirectory = Path.Combine(Application.persistentDataPath, "UserFiles");
        dataFilePath = Path.Combine(Application.persistentDataPath, "pinInfoData.json");

        if (!Directory.Exists(userFilesDirectory))
            Directory.CreateDirectory(userFilesDirectory);

        LoadFromFile();
        UpdatePlaceNames();
        CreatePinsFromSavedData();
    }

    private void CreatePinsFromSavedData()
    {
        for (int i = 0; i < pinInfos.Count; i++)
        {
            var pinData = pinInfos[i];
            Vector3 position = new Vector3(pinData.positionX, pinData.positionY, pinData.positionZ);
            _map.CreatePinAtPosition(position, i);
        }
    }

    public void SavePinInfo(PinInfo pinInfo, string spriteFilePath, string audioFilePath, Vector3 position)
    {
        string spriteFileName = CopyFileToUserDirectory(spriteFilePath);
        string audioFileName = CopyFileToUserDirectory(audioFilePath);

        var pinInfoData = new PinInfoData
        {
            spriteFileName = spriteFileName,
            placeName = pinInfo.PlaceName,
            placeDescription = pinInfo.PlaceDescription,
            placeType = pinInfo.PlaceType,
            audioFileName = audioFileName,
            positionX = position.x,
            positionY = position.y,
            positionZ = position.z
        };

        pinInfos.Add(pinInfoData);
        _placeNames.Add(pinInfo.PlaceName);
        RequestSave();
    }

    public void UpdatePinInfo(int index, PinInfo pinInfo, string spriteFilePath, string audioFilePath, Vector3 position, bool imageChanged = false, bool audioChanged = false)
    {
        if (index < 0 || index >= pinInfos.Count)
            return;

        string oldPlaceName = pinInfos[index].placeName;
        string spriteFileName;
        string audioFileName;

        if (imageChanged)
        {
            spriteFileName = CopyFileToUserDirectory(spriteFilePath);
            DeleteFileFromUserDirectory(pinInfos[index].spriteFileName);
            _spriteCache.TryRemove(pinInfos[index].spriteFileName, out _);
        }
        else
        {
            spriteFileName = pinInfos[index].spriteFileName;
        }

        if (audioChanged)
        {
            audioFileName = CopyFileToUserDirectory(audioFilePath);
            DeleteFileFromUserDirectory(pinInfos[index].audioFileName);
        }
        else
        {
            audioFileName = pinInfos[index].audioFileName;
        }

        var pinInfoData = new PinInfoData
        {
            spriteFileName = spriteFileName,
            placeName = pinInfo.PlaceName,
            placeDescription = pinInfo.PlaceDescription,
            placeType = pinInfo.PlaceType,
            audioFileName = audioFileName,
            positionX = position.x,
            positionY = position.y,
            positionZ = position.z
        };

        pinInfos[index] = pinInfoData;
        _placeNames.Remove(oldPlaceName);
        _placeNames.Add(pinInfo.PlaceName);
        RequestSave();

        if (_loadedPinInfos.ContainsKey(index))
        {
            _loadedPinInfos.Remove(index);
        }
    }

    public bool IsPlaceNameExists(string placeName, int excludeIndex = -1)
    {
        if (excludeIndex == -1)
            return _placeNames.Contains(placeName);

        return pinInfos.Where((p, index) => index != excludeIndex).Any(p => p.placeName == placeName);
    }

    public void LoadPinInfoAsync(int index, System.Action<PinInfo> onLoaded)
    {
        if (index < 0 || index >= pinInfos.Count)
        {
            onLoaded?.Invoke(null);
            return;
        }

        if (_loadedPinInfos.TryGetValue(index, out PinInfo cachedPinInfo))
        {
            onLoaded?.Invoke(cachedPinInfo);
            return;
        }

        StartCoroutine(LoadPinInfoCoroutine(index, onLoaded));
    }

    public PinInfo LoadPinInfo(int index)
    {
        if (index >= 0 && index < pinInfos.Count)
        {
            var data = pinInfos[index];
            Sprite loadedSprite = LoadSpriteFromFile(data.spriteFileName);

            return new PinInfo
            {
                PlaceSprite = loadedSprite,
                PlaceName = data.placeName,
                PlaceDescription = data.placeDescription,
                PlaceType = data.placeType,
                AudioClip = null
            };
        }

        return null;
    }

    public PinInfoData GetPinInfoData(int index)
    {
        if (index >= 0 && index < pinInfos.Count)
        {
            return pinInfos[index];
        }

        return null;
    }

    public void DeletePinInfo(int index)
    {
        if (index >= 0 && index < pinInfos.Count)
        {
            var data = pinInfos[index];
            DeleteFileFromUserDirectory(data.spriteFileName);
            DeleteFileFromUserDirectory(data.audioFileName);
            _placeNames.Remove(data.placeName);
            _spriteCache.TryRemove(data.spriteFileName, out _);
            pinInfos.RemoveAt(index);
            RequestSave();

            if (_loadedPinInfos.ContainsKey(index))
            {
                if (!string.IsNullOrEmpty(data.audioFileName))
                {
                    string audioPath = Path.Combine(userFilesDirectory, data.audioFileName);
                    AudioLoadManager.Instance.UnloadAudio(audioPath);
                }

                _loadedPinInfos.Remove(index);
            }
        }
    }

    public void DeleteAllPins()
    {
        for (int i = pinInfos.Count - 1; i >= 0; i--)
        {
            DeletePinInfo(i);
        }

        pinInfos.Clear();
        _placeNames.Clear();
        _loadedPinInfos.Clear();
        _spriteCache.Clear();
        RequestSave();
    }

    public void UpdatePinPosition(int index, Vector3 position)
    {
        if (index < 0 || index >= pinInfos.Count)
            return;

        var data = pinInfos[index];
        data.positionX = position.x;
        data.positionY = position.y;
        data.positionZ = position.z;
        RequestSave();
    }

    private string CopyFileToUserDirectory(string sourcePath)
    {
        if (string.IsNullOrEmpty(sourcePath) || !File.Exists(sourcePath))
        {
            return string.Empty;
        }

        string extension = Path.GetExtension(sourcePath);
        string fileName = $"{System.Guid.NewGuid()}{extension}";
        string destinationPath = Path.Combine(userFilesDirectory, fileName);
        File.Copy(sourcePath, destinationPath, true);
        return fileName;
    }

    private Sprite LoadSpriteFromFile(string fileName)
    {
        if (string.IsNullOrEmpty(fileName))
            return null;

        string fullPath = Path.Combine(userFilesDirectory, fileName);

        if (_spriteCache.TryGetValue(fileName, out Sprite cachedSprite))
        {
            return cachedSprite;
        }

        if (File.Exists(fullPath))
        {
            Sprite sprite = CreateSpriteFromFile(fullPath);

            if (sprite != null)
            {
                _spriteCache[fileName] = sprite;
            }

            return sprite;
        }

        return null;
    }

    private void DeleteFileFromUserDirectory(string fileName)
    {
        if (string.IsNullOrEmpty(fileName))
            return;

        string fullPath = Path.Combine(userFilesDirectory, fileName);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }

    private void SaveToFileImmediate()
    {
        string json = JsonUtility.ToJson(new SerializableList<PinInfoData>(pinInfos));
        File.WriteAllText(dataFilePath, json);
    }

    private void LoadFromFile()
    {
        if (File.Exists(dataFilePath))
        {
            string json = File.ReadAllText(dataFilePath);
            var wrapper = JsonUtility.FromJson<SerializableList<PinInfoData>>(json);
            pinInfos = wrapper.items;
        }
        else
        {
            pinInfos = new();
        }
    }

    private void RequestSave()
    {
        _needsSave = true;

        if (!_isSaving)
        {
            StartCoroutine(DelayedSave());
        }
    }

    private IEnumerator DelayedSave()
    {
        _isSaving = true;
        yield return new WaitForSeconds(0.5f);

        while (_needsSave)
        {
            _needsSave = false;
            SaveToFileImmediate();
        }

        _isSaving = false;
    }

    private IEnumerator LoadPinInfoCoroutine(int index, System.Action<PinInfo> onLoaded)
    {
        var data = pinInfos[index];
        Sprite loadedSprite = LoadSpriteFromFile(data.spriteFileName);
        AudioClip loadedAudio = null;
        bool audioLoaded = false;

        if (!string.IsNullOrEmpty(data.audioFileName))
        {
            string audioPath = Path.Combine(userFilesDirectory, data.audioFileName);
            AudioLoadManager.Instance.LoadAudio(audioPath, (audioClip) => {
                loadedAudio = audioClip;
                audioLoaded = true;
            });
        }
        else
        {
            audioLoaded = true;
        }

        yield return new WaitUntil(() => audioLoaded);

        PinInfo pinInfo = new PinInfo
        {
            PlaceSprite = loadedSprite,
            PlaceName = data.placeName,
            PlaceDescription = data.placeDescription,
            PlaceType = data.placeType,
            AudioClip = loadedAudio
        };

        _loadedPinInfos[index] = pinInfo;
        onLoaded?.Invoke(pinInfo);
    }

    private Sprite CreateSpriteFromFile(string path)
    {
        if (string.IsNullOrEmpty(path) || !File.Exists(path))
            return null;

        byte[] imageData = File.ReadAllBytes(path);
        Texture2D texture = new Texture2D(2, 2);

        if (texture.LoadImage(imageData))
        {
            return Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f),
                100f
            );
        }

        return null;
    }

    private void UpdatePlaceNames()
    {
        _placeNames.Clear();

        foreach (var pin in pinInfos)
        {
            _placeNames.Add(pin.placeName);
        }
    }
}

[System.Serializable]
public class SerializableList<T>
{
    public List<T> items;
    public SerializableList(List<T> items) { this.items = items; }
}