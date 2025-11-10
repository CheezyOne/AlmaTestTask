using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class AudioLoadManager : Singleton<AudioLoadManager>
{
    private Dictionary<string, AudioClip> _loadedAudioClips = new Dictionary<string, AudioClip>();
    private Dictionary<string, System.Action<AudioClip>> _pendingLoadCallbacks = new Dictionary<string, System.Action<AudioClip>>();

    public void LoadAudio(string filePath, System.Action<AudioClip> onLoaded)
    {
        if (_loadedAudioClips.TryGetValue(filePath, out AudioClip cachedClip))
        {
            onLoaded?.Invoke(cachedClip);
            return;
        }

        if (_pendingLoadCallbacks.ContainsKey(filePath))
        {
            _pendingLoadCallbacks[filePath] += onLoaded;
            return;
        }

        _pendingLoadCallbacks[filePath] = onLoaded;
        StartCoroutine(LoadAudioCoroutine(filePath));
    }

    private IEnumerator LoadAudioCoroutine(string filePath)
    {
        string fileExtension = System.IO.Path.GetExtension(filePath).ToLower();
        AudioType audioType = GetAudioType(fileExtension);

        if (audioType == AudioType.UNKNOWN)
        {
            InvokeCallbacks(filePath, null);
            yield break;
        }

        string fileUrl = "file://" + filePath;

        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(fileUrl, audioType))
        {
            yield return www.SendWebRequest();
            AudioClip audioClip = null;

            if (www.result == UnityWebRequest.Result.Success)
            {
                audioClip = DownloadHandlerAudioClip.GetContent(www);
                audioClip.name = System.IO.Path.GetFileNameWithoutExtension(filePath);
                _loadedAudioClips[filePath] = audioClip;
            }
            else
            {
                Debug.LogError($"Ошибка загрузки аудио {filePath}: {www.error}");
            }

            InvokeCallbacks(filePath, audioClip);
        }
    }

    private void InvokeCallbacks(string filePath, AudioClip audioClip)
    {
        if (_pendingLoadCallbacks.TryGetValue(filePath, out System.Action<AudioClip> callback))
        {
            callback?.Invoke(audioClip);
            _pendingLoadCallbacks.Remove(filePath);
        }
    }

    private AudioType GetAudioType(string fileExtension)
    {
        switch (fileExtension)
        {
            case ".wav": return AudioType.WAV;
            case ".mp3": return AudioType.MPEG;
            case ".ogg": return AudioType.OGGVORBIS;
            case ".aiff": return AudioType.AIFF;
            default: return AudioType.UNKNOWN;
        }
    }

    public void UnloadAudio(string filePath)
    {
        if (_loadedAudioClips.TryGetValue(filePath, out AudioClip clip))
        {
            Destroy(clip);
            _loadedAudioClips.Remove(filePath);
        }
    }
}