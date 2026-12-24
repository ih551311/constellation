using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 묶음 하나를 진행한다. 대형을 갖춰 걸어가고, 적 무리를 만나 싸우기를 되풀이한다.
public class Battle : MonoBehaviour
{
    // 탱커, 근접, 원거리, 회복이 서는 앞뒤 자리 (임시 값)
    static readonly float[] RoleDepth = { 0f, -1f, -2.3f, -3.5f };
    const float WaveGap = 8f;       // 웨이브마다 앞으로 걸어가는 거리
    const float EnemyDistance = 12f;
    const float HoverPixels = 70f;  // 1080p 기준

    public Unit fairyPrefab;
    public Unit enemyPrefab;
    public Text progress;

    readonly List<Unit> team = new List<Unit>();
    readonly Dictionary<Unit, Vector3> formation = new Dictionary<Unit, Vector3>();

    void Start()
    {
        foreach (var sameRole in TemporaryTeam().GroupBy(f => f.role))
        {
            var fairies = sameRole.ToList();
            for (int i = 0; i < fairies.Count; i++)
            {
                float side = (i - (fairies.Count - 1) / 2f) * 1.3f;
                var place = new Vector3(RoleDepth[(int)sameRole.Key], 0f, side);
                var unit = Instantiate(fairyPrefab, place, Quaternion.Euler(0f, 90f, 0f));
                unit.Setup(fairies[i]);
                formation[unit] = place;
                team.Add(unit);
            }
        }
        StartCoroutine(Advance());
    }

    // 출전 편성(11번)이 생기기 전까지: 역할마다 마지막에 만든 요정이 나가고, 없는 역할은 시험용 요정이 채운다
    static IEnumerable<FairyData> TemporaryTeam()
    {
        var saved = SaveData.Load().fairies;
        foreach (Role role in Enum.GetValues(typeof(Role)))
            yield return saved.LastOrDefault(f => f.role == role) ?? FairyData.Roll(new StarPhoto(), role);
    }

    IEnumerator Advance()
    {
        float front = 0f;
        for (int stage = 1; stage <= Stages.Count; stage++)
        {
            for (int wave = 1; wave <= Stages.WaveCount(stage); wave++)
            {
                progress.text = $"스테이지 {stage}    {wave} / {Stages.WaveCount(stage)}";
                front += WaveGap;
                yield return March(front);
                Spawn(Stages.Enemies(stage, wave), stage, front + EnemyDistance);
                yield return null; // 적이 목록에 들어갈 때까지
                while (Unit.Alive(false).Any()) yield return null;
                if (!Unit.Alive(true).Any()) yield break;
            }
        }
        progress.text = "첫째 묶음 끝"; // 승리 화면은 9번에서 만든다
    }

    // 다음 자리로 걸어가며 대형을 다시 갖춘다
    IEnumerator March(float front)
    {
        foreach (var unit in team) unit.Rally = formation[unit] + Vector3.right * front;

        float giveUp = Time.time + 8f; // 회복하느라 늦는 요정을 끝없이 기다리지 않는다
        while (Time.time < giveUp && Unit.Alive(true).Any(u => Vector3.Distance(u.transform.position, u.Rally) > 0.8f))
            yield return null;
    }

    void Spawn(EnemyKind[] kinds, int stage, float x)
    {
        // 단단한 적과 근접형이 앞, 원거리형이 뒤에 오도록 세운다
        var order = kinds.OrderBy(k => k == EnemyKind.Ranged).ToArray();
        for (int i = 0; i < order.Length; i++)
        {
            int row = i / 3, inRow = Mathf.Min(3, order.Length - row * 3);
            var place = new Vector3(x + row * 1.8f, 0f, (i % 3 - (inRow - 1) / 2f) * 1.9f);
            Instantiate(enemyPrefab, place, Quaternion.Euler(0f, -90f, 0f)).Setup(order[i], Stages.Power(stage));
        }
    }

    void Update()
    {
        if (Mouse.current == null) return;
        Vector2 cursor = Mouse.current.position.ReadValue();
        float reach = HoverPixels * Screen.height / 1080f;
        float Gap(Unit u) => Vector2.Distance(cursor, Camera.main.WorldToScreenPoint(u.Center));

        var hovered = team.Where(u => u.enabled && Gap(u) < reach).OrderBy(Gap).FirstOrDefault();
        foreach (var unit in team) unit.Constellation.gameObject.SetActive(unit == hovered);
    }
}
