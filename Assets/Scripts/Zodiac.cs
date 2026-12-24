using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 밤하늘에 늘 같은 자리에 있는 업적 별자리 12개(황도 12궁). 모양은 알아보기 쉽게 줄여 그렸다.
public static class Zodiac
{
    public class Sign
    {
        public string name;
        public Vector2[] stars; // 가운데가 (0, 0)이고 한쪽 끝까지가 1쯤인 좌표
        public Vector2Int[] lines;
    }

    public const int IdStep = 100; // 별 번호 = 별자리 번호 x 100 + 그 안의 순서
    const float HalfAngle = 12f;   // 별자리의 반쪽이 하늘에서 차지하는 각도 (임시 값)

    public static readonly Sign[] All =
    {
        New("양자리", "-.9,.5 .3,.25 .75,-.05 .9,-.4", "0-1 1-2 2-3"),
        New("황소자리", "-.9,.9 -1,.3 0,-.1 .1,.25 .4,-.2 .8,-.65", "0-3 3-4 4-2 2-1 4-5"),
        New("쌍둥이자리", "-.4,.8 -.45,.1 -.7,-.8 .3,.85 .2,.1 .45,-.75", "0-1 1-2 3-4 4-5 0-3"),
        New("게자리", "-.1,.9 0,.25 .05,-.15 -.7,-.8 .75,-.6", "0-1 1-2 2-3 2-4"),
        New("사자자리", ".7,-.45 .75,0 .4,.25 .5,.65 .9,.85 -1,-.25 -.6,.2 -.55,-.35", "0-1 1-2 2-3 3-4 2-6 6-5 5-7 7-0 6-7"),
        New("처녀자리", ".1,-.8 .2,-.1 .6,.15 1,.35 -.1,.35 -.05,.85 -.5,-.3 -.95,-.1", "0-1 1-2 2-3 1-4 4-5 0-6 6-7"),
        New("천칭자리", "0,.8 -.65,.2 .6,.25 -.75,-.6 .5,-.7", "0-1 0-2 1-2 1-3 2-4"),
        New("전갈자리", ".85,.95 1,.5 .95,.1 .5,.3 .25,-.05 .1,-.5 -.2,-.85 -.6,-.8 -.85,-.45 -.55,-.2", "0-3 1-3 2-3 3-4 4-5 5-6 6-7 7-8 8-9"),
        New("궁수자리", ".95,-.1 .5,0 .4,-.55 .15,.45 -.15,0 -.55,.2 -.45,-.55 -.9,-.15", "0-1 1-2 2-0 1-3 3-4 1-4 4-5 5-7 7-6 6-2 4-6"),
        New("염소자리", ".95,.6 .85,.25 .35,-.65 -.1,-.7 -.9,.1 -.5,.15 .1,.1", "0-1 1-2 2-3 3-4 4-5 5-6 6-1"),
        New("물병자리", "1,.1 .5,.5 .1,.7 -.25,.4 -.15,0 -.45,-.35 -.35,-.8 .35,-.2", "0-1 1-2 2-3 3-4 4-5 5-6 1-7"),
        New("물고기자리", ".95,0 .8,.4 .4,.35 .35,-.05 .65,-.3 0,-.3 -.45,-.5 -.9,-.75 -.75,-.1 -.65,.4 -.8,.85", "0-1 1-2 2-3 3-4 4-0 3-5 5-6 6-7 7-8 8-9 9-10"),
    };

    // 실제 황도처럼 하늘을 비스듬히 한 바퀴 돈다
    public static Vector3 Direction(int sign, int star)
    {
        float turn = 30f * sign;
        var center = Quaternion.Euler(-18f - 23f * Mathf.Sin(turn * Mathf.Deg2Rad), turn, 0f);
        Vector2 place = All[sign].stars[star] * Mathf.Tan(HalfAngle * Mathf.Deg2Rad);
        return (center * new Vector3(place.x, place.y, 1f)).normalized;
    }

    public static StarPhoto Sketch(int sign) =>
        new StarPhoto { stars = All[sign].stars.ToList(), lines = All[sign].lines.ToList() };

    // 정해진 선을 모두 이은 별자리. 다른 별에 선을 더 이어도 된다
    public static List<int> Found(StarPhoto photo)
    {
        if (photo.ids.Count != photo.stars.Count) return new List<int>(); // 업적이 생기기 전에 찍은 사진
        var linked = new HashSet<Vector2Int>();
        foreach (var line in photo.lines)
        {
            linked.Add(new Vector2Int(photo.ids[line.x], photo.ids[line.y]));
            linked.Add(new Vector2Int(photo.ids[line.y], photo.ids[line.x]));
        }
        return Enumerable.Range(0, All.Length)
            .Where(sign => All[sign].lines.All(l => linked.Contains(l + Vector2Int.one * (sign * IdStep)))).ToList();
    }

    static Sign New(string name, string stars, string lines)
    {
        float Number(string text) => float.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
        return new Sign
        {
            name = name,
            stars = stars.Split(' ').Select(s => s.Split(',')).Select(p => new Vector2(Number(p[0]), Number(p[1]))).ToArray(),
            lines = lines.Split(' ').Select(l => l.Split('-')).Select(p => new Vector2Int(int.Parse(p[0]), int.Parse(p[1]))).ToArray(),
        };
    }
}
