using System.Linq;
using UnityEditor;
using UnityEngine;

// 업적 별자리의 별이 너무 붙어 있지 않은지, 찾았는지 판정이 맞는지 검사한다. 틀리면 콘솔에 오류가 뜬다.
public static class ZodiacCheck
{
    [MenuItem("별자리/업적 별자리 검사 (시험용)")]
    static void Run()
    {
        for (int i = 0; i < Zodiac.All.Length; i++)
        {
            var sign = Zodiac.All[i];
            var photo = Zodiac.Sketch(i);
            photo.ids = Enumerable.Range(0, sign.stars.Length).Select(s => i * Zodiac.IdStep + s).ToList();
            for (int a = 0; a < sign.stars.Length; a++)
                for (int b = 0; b < a; b++)
                    Debug.Assert(Vector2.Distance(sign.stars[a], sign.stars[b]) >= 0.3f, $"{sign.name}: 별 {b}, {a}가 너무 가깝습니다.");
            Debug.Assert(photo.LinkedStars().Count == sign.stars.Length && photo.IsOneGroup(), $"{sign.name}: 이어지지 않은 별이 있습니다.");
            Debug.Assert(Zodiac.Found(photo).SequenceEqual(new[] { i }), $"{sign.name}: 모두 이었는데 찾지 못했습니다.");
            photo.lines = photo.lines.Select(l => new Vector2Int(l.y, l.x)).ToList();
            Debug.Assert(Zodiac.Found(photo).Count == 1, $"{sign.name}: 거꾸로 이으면 찾지 못합니다.");
            photo.lines.RemoveAt(0);
            Debug.Assert(Zodiac.Found(photo).Count == 0, $"{sign.name}: 선이 모자란데 찾았습니다.");
        }
        Debug.Log("업적 별자리 검사 끝");
    }
}
