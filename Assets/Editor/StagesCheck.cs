using System.Linq;
using UnityEditor;
using UnityEngine;

// 웨이브 20개의 적 구성이 규칙에 맞는지 검사한다. 틀리면 콘솔에 오류가 뜬다.
public static class StagesCheck
{
    [MenuItem("별자리/웨이브 검사 (시험용)")]
    static void Run()
    {
        Debug.Assert(Stages.WaveCount == 20 && Stages.WaveNames.Length == Stages.WaveCount, "웨이브 수와 이름 수가 다릅니다.");
        for (int wave = 1; wave <= Stages.WaveCount; wave++)
            for (int stage = 1; stage <= Stages.PerWave; stage++)
                for (int group = 1; group <= Stages.GroupsPerStage; group++)
                {
                    var enemies = Stages.Enemies(wave, stage, group);
                    string place = $"웨이브 {wave} 스테이지 {stage} 무리 {group}";
                    Debug.Assert(enemies.Length >= 1 && enemies.Length <= 8 && enemies.All(e => (int)e >= 0), place + ": 적이 잘못됐습니다.");
                    bool last = stage == Stages.PerWave && group == Stages.GroupsPerStage;
                    Debug.Assert(Stages.HasBoss(wave, stage, group) == last, place + ": 보스 자리가 다릅니다.");
                }
        Debug.Log("웨이브 검사 끝");
    }
}
