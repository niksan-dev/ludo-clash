using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public static class SaveDataManager
{
    private static string fileName;
    //private static string path = Application.persistentDataPath + "/" + fileName;

    public static void Save<T>(T data, string _filename)
    {
        string path = PathString(_filename);
        Debug.Log($"path : {path}");
        BinaryFormatter bf = new BinaryFormatter();
        FileStream file = File.Create(path);
        bf.Serialize(file, data);
        file.Close();
    }

    public static T Load<T>(string _filename) where T : new()
    {
        string path = PathString(_filename);
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<T>(json);
        }
        else
        {
            Debug.LogWarning($"⚠️ Save file not found: {path}");
            return new T(); // return default new object
        }
    }

    public static void SaveWithoutBinary<T>(T data, string _filename)
    {
        string path = PathString(_filename);
        Debug.Log($"Path : {path}");
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }

    public static T LoadWithoutBinary<T>(string fileName) where T : new()
    {
        string path = Path.Combine(Application.persistentDataPath, fileName + ".json");

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<T>(json);
        }
        else
        {
            Debug.LogWarning($"⚠️ Save file not found: {path}");
            return new T(); // return new empty object
        }
    }

    static string PathString(string file)
    {
        return Path.Combine(Application.persistentDataPath, file);
    }
}