using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 전투 씬을 시작하고, 마우스를 올린 요정의 별자리를 띄운다.
public class Battle : MonoBehaviour
{
    // 탱커, 근접, 원거리, 회복이 서는 앞뒤 자리 (임시 값)
    static readonly float[] RoleDepth = { 0f, -1f, -2.3f, -3.5f };
    const float HoverPixels = 70f; // 1080p 기준

    public Unit fairyPrefab;
    public Unit enemyPrefab;

    readonly List<Unit> team = new List<Unit>();

    void Start()
    {
        foreach (var sameRole in TemporaryTeam().GroupBy(f => f.role))
        {
            var fairies = sameRole.ToList();
            for (int i = 0; i < fairies.Count; i++)
            {
                float side = (i - (fairies.Count - 1) / 2f) * 1.3f;
                var place = new Vector3(-4f + RoleDepth[(int)sameRole.Key], 0f, side);
                var unit = Instantiate(fairyPrefab, place, Quaternion.Euler(0f, 90f, 0f));
                unit.Setup(fairies[i]);
                team.Add(unit);
            }
        }

        for (int i = 0; i < 4; i++)
            Instantiate(enemyPrefab, new Vector3(6f + i % 2, 0f, (i - 1.5f) * 1.4f), Quaternion.Euler(0f, -90f, 0f));
    }

    // 출전 편성(11번)이 생기기 전까지: 역할마다 마지막에 만든 요정이 나가고, 없는 역할은 시험용 요정이 채운다
    static IEnumerable<FairyData> TemporaryTeam()
    {
        var saved = SaveData.Load().fairies;
        foreach (Role role in Enum.GetValues(typeof(Role)))
            yield return saved.LastOrDefault(f => f.role == role) ?? FairyData.Roll(new StarPhoto(), role);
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
