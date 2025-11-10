using UnityEngine;
using SFB; // Standalone File Browser namespace

public class FilesManager : Singleton<FilesManager>
{
    /// <summary>
    /// Открывает диалог выбора изображения
    /// </summary>
    /// <returns>Путь к выбранному файлу или пустая строка если отменено</returns>
    public string[] OpenMultipleImages()
    {
        var extensions = new[] {
            new ExtensionFilter("Image Files", "png", "jpg", "jpeg", "bmp", "tga")
        };

        string[] paths = StandaloneFileBrowser.OpenFilePanel(
            "Выберите изображения",
            "",
            extensions,
            true
        );

        if (paths.Length > 0)
        {
            Debug.Log($"Выбрано {paths.Length} изображений");
        }

        return paths;
    }

    /// <summary>
    /// Открывает диалог для сохранения файла
    /// </summary>
    /// <param name="defaultName">Имя файла по умолчанию</param>
    /// <returns>Путь для сохранения или пустая строка если отменено</returns>
    public string SaveFileDialog(string defaultName = "pin_data.json")
    {
        var extensions = new[] {
            new ExtensionFilter("JSON Files", "json"),
            new ExtensionFilter("All Files", "*")
        };

        string path = StandaloneFileBrowser.SaveFilePanel(
            "Сохранить файл",
            "",
            defaultName,
            extensions
        );

        if (!string.IsNullOrEmpty(path))
        {
            Debug.Log($"Выбрано место сохранения: {path}");
        }

        return path;
    }

    /// <summary>
    /// Открывает диалог выбора папки
    /// </summary>
    /// <returns>Путь к выбранной папке или пустая строка если отменено</returns>
    public string OpenFolderDialog()
    {
        string[] paths = StandaloneFileBrowser.OpenFolderPanel(
            "Выберите папку",
            "",
            false
        );

        if (paths.Length > 0 && !string.IsNullOrEmpty(paths[0]))
        {
            Debug.Log($"Выбрана папка: {paths[0]}");
            return paths[0];
        }

        return string.Empty;
    }

    public void OpenImageFile(System.Action<string> onFileSelected)
    {
        var extensions = new[] {
            new ExtensionFilter("Image Files", "png", "jpg", "jpeg", "bmp", "tga")
        };

        string[] paths = StandaloneFileBrowser.OpenFilePanel(
            "Выберите изображение",
            "",
            extensions,
            false
        );

        if (paths.Length > 0 && !string.IsNullOrEmpty(paths[0]))
        {
            onFileSelected?.Invoke(paths[0]);
        }
        else
        {
            onFileSelected?.Invoke(string.Empty);
        }
    }

    public void OpenAudioFile(System.Action<string> onFileSelected)
    {
        var extensions = new[] {
            new ExtensionFilter("Audio Files", "mp3", "wav", "ogg", "aiff")
        };

        string[] paths = StandaloneFileBrowser.OpenFilePanel(
            "Выберите аудио файл",
            "",
            extensions,
            false
        );

        if (paths.Length > 0 && !string.IsNullOrEmpty(paths[0]))
        {
            onFileSelected?.Invoke(paths[0]);
        }
        else
        {
            onFileSelected?.Invoke(string.Empty);
        }
    }
}