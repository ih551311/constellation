using System.Linq;

public enum EnemyKind { Melee, Ranged, Fast, Tough, Boss }

// 첫째 묶음(1~10)의 웨이브별 적 구성. 글자 하나가 적 한 마리다.
// M 근접형, R 원거리형, F 빠른 적, T 단단한 적, B 보스
public static class Stages
{
    // 임시 값: 21번에서 맞춘다.
    static readonly string[][] waves =
    {
        new[] { "M", "M", "MM" },
        new[] { "M", "MM", "MF" },
        new[] { "MM", "MF", "MMF" },
        new[] { "MR", "MM", "MRF" },
        new[] { "MMF", "MRR", "MMRF" },
        new[] { "T", "MMR", "TFF" },
        new[] { "TM", "MRRF", "TMF" },
        new[] { "TMR", "MMFF", "TMRF" },
        new[] { "TMRF", "MMRRF", "TTF" },
        new[] { "TMMR", "TMRFF", "BRR" },
    };

    public static int Count => waves.Length;

    public static int TotalWaves => waves.Sum(stage => stage.Length);

    public static int WaveCount(int stage) => waves[stage - 1].Length;

    public static EnemyKind[] Enemies(int stage, int wave) =>
        waves[stage - 1][wave - 1].Select(letter => (EnemyKind)"MRFTB".IndexOf(letter)).ToArray();

    public static bool HasBoss(int stage, int wave) => waves[stage - 1][wave - 1].Contains("B");

    // 스테이지가 오를수록 적의 체력과 공격력이 커진다 (임시 값)
    public static float Power(int stage) => 0.6f + 0.1f * (stage - 1);
}
