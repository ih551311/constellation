using System.Linq;
using UnityEngine;

// 전투 씬을 시작한다. 지금은 요정 1명과 적 1마리만 내보낸다.
public class Battle : MonoBehaviour
{
    public Unit fairyPrefab;
    public Unit enemyPrefab;

    void Start()
    {
        // 출전 편성(11번)이 생기기 전까지는 마지막에 만든 요정이 나가고, 없으면 시험용 요정이 나간다
        var fairy = SaveData.Load().fairies.LastOrDefault() ?? FairyData.Roll(new StarPhoto(), Role.Melee);

        var unit = Instantiate(fairyPrefab, new Vector3(-6f, 0f, 0f), Quaternion.Euler(0f, 90f, 0f));
        unit.maxHealth = fairy.health;
        unit.attack = fairy.attack;

        Instantiate(enemyPrefab, new Vector3(6f, 0f, 1f), Quaternion.Euler(0f, -90f, 0f));
    }
}
