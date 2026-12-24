using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 찍은 사진 한 장. 아직 요정으로 만들지 않은 사진은 한 장만 저장된다.
[Serializable]
public class StarPhoto
{
    // 사진 가운데가 (0, 0)이고 위쪽 끝이 y = 1인 좌표
    public List<Vector2> stars = new List<Vector2>();

    static string FilePath => Path.Combine(Application.persistentDataPath, "photo.json");

    public void Save() => File.WriteAllText(FilePath, JsonUtility.ToJson(this));

    // 저장된 사진이 없으면 null
    public static StarPhoto Load() =>
        File.Exists(FilePath) ? JsonUtility.FromJson<StarPhoto>(File.ReadAllText(FilePath)) : null;

    public static void Delete() => File.Delete(FilePath);
}
