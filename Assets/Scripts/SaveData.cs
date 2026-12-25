using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using UnityEngine;

// 게임 진행 저장. 나중에 더한 항목이 예전 저장 파일에 없으면 여기 적힌 처음 값이 쓰인다.
[Serializable]
public class SaveData
{
    public List<FairyData> fairies = new List<FairyData>();
    public int[] madeByRole = new int[4]; // 자동 이름의 순번. 요정이 사라져도 줄지 않는다

    public int squadSize = 1; // 한 번에 출전하는 요정 수
    public int storage = FirstStorage; // 보관할 수 있는 요정 수
    public int coins = 300; // 임시 값: 처음에 주는 코인
    public int gems;
    public int films = 1;
    public int clearedBundles; // 깬 웨이브 수. 저장 파일에 들어가므로 이름을 바꾸지 않는다
    public List<int> resumeStages = new List<int>(); // 웨이브마다 이어서 시작할 스테이지. ResumeStage로 읽는다
    public int bestStage; // 끝없는 모드에서 가장 멀리 간 스테이지

    // 업적
    public List<int> foundSigns = new List<int>(); // 밤하늘에서 찾은 별자리
    public List<string> metSkills = new List<string>();
    public int bossKills;
    public int cleanClears; // 아무도 쓰러지지 않고 웨이브를 깬 횟수
    public List<string> achieved = new List<string>();
    public List<string> rewarded = new List<string>();

    public List<int> lineColors = new List<int> { 0 }; // 가진 별자리 선 색

    public const int FirstStorage = 6; // 임시 값

    static string FilePath => Path.Combine(Application.persistentDataPath, "save.json");

    public static SaveData Load() =>
        File.Exists(FilePath) ? JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath)) : new SaveData();

    public void Save()
    {
        Achievements.Check(this);
        Write(FilePath, JsonUtility.ToJson(this));
    }

    // 쓰다가 꺼져도 원래 저장이 망가지지 않게, 다 쓴 뒤에 바꿔치기한다
    public static void Write(string path, string text)
    {
        string temp = path + ".tmp";
        File.WriteAllText(temp, text);
        for (int left = 10; ; left--)
        {
            try
            {
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
                return;
            }
            catch (Exception e) when (left > 0 && (e is IOException || e is UnauthorizedAccessException))
            {
                Thread.Sleep(50); // 백신 같은 다른 프로그램이 파일을 잠깐 붙잡고 있을 때
            }
        }
    }

    public int ResumeStage(int wave) => wave <= resumeStages.Count ? resumeStages[wave - 1] : 1;

    public void SetResumeStage(int wave, int stage)
    {
        while (resumeStages.Count < wave) resumeStages.Add(1);
        resumeStages[wave - 1] = stage;
    }

    public string NextAutoName(Role role) => $"{Skills.RoleNames[(int)role]} {madeByRole[(int)role] + 1}호";

    public void Add(FairyData fairy)
    {
        if (string.IsNullOrWhiteSpace(fairy.name)) fairy.name = NextAutoName(fairy.role);
        madeByRole[(int)fairy.role]++;
        fairies.Add(fairy);
    }
}
