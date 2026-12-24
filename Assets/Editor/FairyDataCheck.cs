using System.Linq;
using UnityEditor;
using UnityEngine;

// 요정 능력 뽑기와 자동 이름을 검사한다. 틀리면 콘솔에 오류가 뜬다.
public static class FairyDataCheck
{
    [MenuItem("별자리/요정 능력 검사 (시험용)")]
    static void Run()
    {
        const int count = 40000;
        var random = new System.Random(1);
        var fairies = Enumerable.Range(0, count)
            .Select(i => FairyData.Roll(new StarPhoto { seed = random.Next() }, (Role)(i % 4))).ToArray();

        int[] expected = { 40, 30, 18, 9, 3 };
        for (int grade = 1; grade <= 5; grade++)
        {
            float percent = 100f * fairies.Count(f => f.grade == grade) / count;
            Debug.Assert(Mathf.Abs(percent - expected[grade - 1]) < 1f, $"{grade}등급이 {percent}%로 나옵니다.");
        }
        Debug.Assert(fairies.All(f => Skills.Find(f.skill).role == f.role), "역할에 맞지 않는 스킬이 나왔습니다.");
        Debug.Assert(fairies.Select(f => f.skill).Distinct().Count() == Skills.All.Count(s => s.ready), "나오지 않는 스킬이 있거나, 아직 없는 스킬이 나왔습니다.");

        var photo = new StarPhoto { seed = 7 };
        Debug.Assert(JsonUtility.ToJson(FairyData.Roll(photo, Role.Tank)) == JsonUtility.ToJson(FairyData.Roll(photo, Role.Tank)), "같은 사진인데 능력이 바뀝니다.");
        Debug.Assert(FairyData.Roll(photo, Role.Tank).grade == FairyData.Roll(photo, Role.Healer).grade, "역할을 바꾸면 등급이 바뀝니다.");

        var save = new SaveData();
        save.Add(new FairyData { role = Role.Tank, name = "콩별" });
        save.Add(new FairyData { role = Role.Tank, name = "  " });
        save.fairies.RemoveAt(1);
        save.Add(new FairyData { role = Role.Tank, name = "" });
        save.Add(new FairyData { role = Role.Healer, name = "" });
        Debug.Assert(string.Join(",", save.fairies.Select(f => f.name)) == "콩별,탱커 3호,회복 1호", "자동 이름이 다릅니다: " + string.Join(",", save.fairies.Select(f => f.name)));
        Debug.Log("요정 능력 검사 끝");
    }
}
