using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// 찍은 사진 한 장과 그 위에 이은 선. 아직 요정으로 만들지 않은 사진은 한 장만 저장된다.
[Serializable]
public class StarPhoto
{
    // 사진 가운데가 (0, 0)이고 위쪽 끝이 y = 1인 좌표
    public List<Vector2> stars = new List<Vector2>();

    // 별마다 업적 별자리의 별 번호. 일반 별은 -1
    public List<int> ids = new List<int>();

    // 선 하나가 잇는 두 별의 번호. 그은 순서대로 쌓인다
    public List<Vector2Int> lines = new List<Vector2Int>();

    // 요정 능력을 뽑는 씨앗. 찍는 순간 정해진다
    public int seed;

    // 등급을 본 사진은 다시 찍을 수 없다. 껐다 켜서 좋은 등급이 나올 때까지 되풀이하지 못하게
    public bool revealed;

    static string FilePath => Path.Combine(Application.persistentDataPath, "photo.json");

    public void Save() => SaveData.Write(FilePath, JsonUtility.ToJson(this));

    // 저장된 사진이 없으면 null
    public static StarPhoto Load() =>
        File.Exists(FilePath) ? JsonUtility.FromJson<StarPhoto>(File.ReadAllText(FilePath)) : null;

    public static void Delete() => File.Delete(FilePath);

    public HashSet<int> LinkedStars() => new HashSet<int>(lines.SelectMany(l => new[] { l.x, l.y }));

    // 별이 2개보다 적으면 선을 그을 수 없으므로, 진행이 막히지 않게 그대로 완성으로 친다
    public bool IsComplete() => stars.Count < 2 || IsOneGroup();

    public bool IsOneGroup()
    {
        if (lines.Count == 0) return false;

        var reached = new HashSet<int> { lines[0].x };
        bool grew = true;
        while (grew)
        {
            grew = false;
            foreach (var line in lines)
                if (reached.Contains(line.x) != reached.Contains(line.y))
                {
                    reached.Add(line.x);
                    reached.Add(line.y);
                    grew = true;
                }
        }
        return reached.Count == LinkedStars().Count;
    }

    // 이은 별만 골라, 가운데를 맞추고 정한 넓이 안에 들어오는 자리를 돌려준다
    public Dictionary<int, Vector2> Fit(Vector2 area)
    {
        IEnumerable<int> shown = LinkedStars();
        if (!shown.Any()) shown = Enumerable.Range(0, stars.Count); // 별이 하나뿐인 사진
        if (!shown.Any()) return new Dictionary<int, Vector2>();

        var min = new Vector2(shown.Min(i => stars[i].x), shown.Min(i => stars[i].y));
        var max = new Vector2(shown.Max(i => stars[i].x), shown.Max(i => stars[i].y));
        float scale = Mathf.Min(area.x / Mathf.Max(max.x - min.x, 0.01f), area.y / Mathf.Max(max.y - min.y, 0.01f));
        return shown.ToDictionary(i => i, i => (stars[i] - (min + max) / 2f) * scale);
    }

    // 같은 두 별을 이미 이었으면 아무것도 하지 않는다
    public void Link(int a, int b)
    {
        if (a != b && !lines.Contains(new Vector2Int(a, b)) && !lines.Contains(new Vector2Int(b, a)))
            lines.Add(new Vector2Int(a, b));
    }
}
