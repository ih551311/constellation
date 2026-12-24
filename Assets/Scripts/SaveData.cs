using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 게임 진행 저장. 지금은 요정 목록만 들어 있다.
[Serializable]
public class SaveData
{
    public List<FairyData> fairies = new List<FairyData>();
    public int[] madeByRole = new int[4]; // 자동 이름의 순번. 요정이 사라져도 줄지 않는다

    public int squadSize = 1; // 한 번에 출전하는 요정 수. 최대 8

    static string FilePath => Path.Combine(Application.persistentDataPath, "save.json");

    public static SaveData Load() =>
        File.Exists(FilePath) ? JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath)) : new SaveData();

    public void Save()
    {
        // 쓰다가 꺼져도 원래 저장이 망가지지 않게, 다 쓴 뒤에 바꿔치기한다
        string temp = FilePath + ".tmp";
        File.WriteAllText(temp, JsonUtility.ToJson(this));
        if (File.Exists(FilePath)) File.Replace(temp, FilePath, null);
        else File.Move(temp, FilePath);
    }

    public string NextAutoName(Role role) => $"{Skills.RoleNames[(int)role]} {madeByRole[(int)role] + 1}호";

    public void Add(FairyData fairy)
    {
        if (string.IsNullOrWhiteSpace(fairy.name)) fairy.name = NextAutoName(fairy.role);
        madeByRole[(int)fairy.role]++;
        fairies.Add(fairy);
    }
}
