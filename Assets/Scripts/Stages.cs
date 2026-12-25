using System.Linq;

public enum EnemyKind { Melee, Ranged, Fast, Tough, Boss }

// 웨이브 20개의 적 구성. 웨이브 하나는 스테이지 10개, 스테이지 하나는 적 무리 3개다. 처음 하는 웨이브 1만 2개다.
// 글자 하나가 적 한 마리다. M 근접형, R 원거리형, F 빠른 적, T 단단한 적, B 보스
public static class Stages
{
    public const int PerWave = 10;
    public const int MostGroups = PerWave * 3; // 전장은 무리가 가장 많은 웨이브에 맞춘 길이다

    public static readonly string[] WaveNames =
    {
        "첫 어둠", "빠른 무리", "숨은 사수", "단단한 벽", "모두 함께", "기습", "벽 뒤 사수", "몰려온 떼", "질주", "큰 고비",
        "화살비", "벽과 질주", "긴 대열", "철벽", "폭풍", "빗속 질주", "요새", "검은 파도", "정예", "두 보스",
    };

    // 스테이지 5와 9가 고비, 6은 쉬어 가는 곳, 10은 보스다. 짜는 규칙은 docs/Level_Design.md에 있다
    static readonly string[][] waves =
    {
        new[] { "M MM", "MM MF", "MM MMR", "MF MMRF", "MMR MMFF", "T MMR", "MFF TMR", "MRR TMFF", "MMRR TMRFF", "TMR BRR" }, // 1 첫 어둠
        new[] { "MF FFF MFF", "MF MFF MFF", "MF MFF MFFF", "MFF MFFF MMFF", "MFF MFFF MMFFF", "MF MFF MFFF", "MFF MFFF MMFF", "MFFF MFFFF MMFFF", "MMFF MFFFF MMFFFFF", "MMF MFFF BRR" }, // 2 빠른 무리
        new[] { "R MR MR", "MR MR MRR", "MR MR MMR", "MR MRR MRR", "MMR MRR MMRR", "MR MR MRR", "MR MRR MMRR", "MMR MRR MMRR", "MRR MMRR MMRRR", "MR MRR BRR" }, // 3 숨은 사수
        new[] { "M T MM", "MM T TM", "T T TM", "MM TM TMM", "T TM TMM", "T MMM TM", "T TM TMM", "TM TM TT", "MMM TT TMMM", "T TM BRR" }, // 4 단단한 벽
        new[] { "MF FFR TF", "MR MFR TM", "MR TF MFRR", "T MFFR TMF", "MFFR TFR TMFR", "MR MFR TM", "MFR TF MFFRR", "TM MFFFR TMFR", "TR MMFFR TMMFR", "TF MFRR BT" }, // 5 모두 함께
        new[] { "FR FFR FFFR", "FR FFR FFRR", "FFR FFFR FFRR", "FFR FFRR FFFRR", "FFFR FFFRR FFFRRR", "FFR FFFR FFRR", "FFR FFRR FFFRR", "FFFR FFFRR FFFRRR", "FFFFR FFFFRR FFFRRRR", "FFFR FFRR BRR" }, // 6 기습
        new[] { "RR T RRR", "T T RRR", "T TR RRRR", "T TR TRR", "TR TRR TRRR", "T RRR TR", "T TR TRR", "RRR TRR TTR", "TR TRR TRRRR", "TR TR BRRR" }, // 7 벽 뒤 사수
        new[] { "MM MMF MMFF", "MMF MMM MMMM", "MMF MMMF MMMMF", "MMFF MMMM MMMMF", "MMMF MMMMF MMMMMF", "MMF MMFF MMMM", "MMFF MMMM MMMMF", "MMMF MMMMF MMMMMF", "MMMFF MMMMMF MMMMMMF", "MMMF MMMFF BMMM" }, // 8 몰려온 떼
        new[] { "FFF FFFF TF", "FFFF FFFF TFF", "FFFF TFF FFFFFFF", "TF FFFFFF TFFFF", "TFF FFFFFFF TFFFFF", "FFFF TF FFFFFF", "TF FFFFFF TFFFF", "FFFFF TFFF TFFFFF", "FFFFFF TFFFFF TFFFFFFF", "TFF FFFFFF BFFF" }, // 9 질주
        new[] { "MR TF MMFR", "T TR MMFFR", "TF TR TMR", "MFFR TMR TMMR", "TFR TMFR TMMFR", "MFR TR TMF", "MFFR TMR TMFR", "TFR TMFR TMMMR", "TFFR TMMR TMMFRR", "TR TMFF BTT" }, // 10 큰 고비
        new[] { "RR FRR FRRR", "FRR RRR FRRR", "FRR FRRR FRRRR", "FFRR RRRR FFRRRR", "RRRR FFFRRR RRRRRR", "FRR FFRR RRRR", "FFRR RRRR FFRRRR", "RRRR FRRRR FFFRRRR", "RRRR FRRRRR FFFRRRRR", "FRRR RRRR BRRR" }, // 11 화살비
        new[] { "FFF TF TFF", "TF TFF TFFF", "TF TFF TTF", "TFF TFFF TFFFFF", "TFFF TTF TTFFF", "TF TFF TFFF", "TFF TFFF TTF", "TFFF TTF TFFFFFF", "TT TFFFFF TTFFFF", "TFF TT BTFF" }, // 12 벽과 질주
        new[] { "MR MMR MMRR", "MMR MRR MMMR", "MRR MMMR MMRRR", "MMMR MMRR MMMRRR", "MMRR MMMRR MMMMRRR", "MMR MMRR MMMRR", "MRR MMMR MMMRRR", "MMRR MMMRR MMMMRRR", "MMMRR MMMRRR MMMMRRRR", "MMMR MMRRR BMMR" }, // 13 긴 대열
        new[] { "T TR TR", "T TR TT", "TR TRR TTR", "TR TT TTR", "TT TTR TTT", "TR TR TT", "TR TT TTR", "TT TTR TTT", "TT TTR TTTR", "TR TT BTT" }, // 14 철벽
        new[] { "MFF MFFR MFFFR", "MFFR MFFFR MFFFRR", "MFFR MFFFFR MMFFFFR", "MFFFR MFFFRR MMFFFFFR", "MFFRR MMFFFFR MMFFFFRR", "MFFR MFFFR MMFFFR", "MFFFR MFFFRR MMFFFFFR", "MFFRR MMFFFFR MFFFFFRR", "MMFFFR MMFFFFRR MFFFFFRR", "MMFFR MFFFFFR BFFFF" }, // 15 폭풍
        new[] { "FFFR FFRR FFFRR", "FFRR FFFRR FFFFRR", "FFRR FFFFRR FFFFRRR", "FFFRR FFFFRR FFFFFRRR", "FFFFRR FFFRRRR FFFFFRRR", "FFFR FFFRR FFFRRR", "FFFRR FFFFRR FFFFFRRR", "FFFFRR FFFFRRR FFFFRRRR", "FFFFFRR FFFFRRRR FFFFFRRR", "FFFRR FFFFFRR BRRFF" }, // 16 빗속 질주
        new[] { "RRR TR TT", "TR TRR TRRR", "TR TT TRRR", "TRR TT TTRR", "TRR TRRR TTTR", "TR TRR TRRR", "TR TRRR TTRR", "TT TRRR TTRRR", "TTR TTRR TTRRRR", "TT TRRR BTRR" }, // 17 요새
        new[] { "MMFF MMFFF MMMMF", "MMFF MMFFFF MMMMFF", "MMFFF MMMMFF MMMMFFF", "MMMFF MMMFFFF MMMMMFFF", "MMMFFF MMMMFFFF MMMMMFFF", "MMFF MMFFFF MMMMFFF", "MMMFF MMMMFF MMMMFFFF", "MMMFFF MMMMFFFF MMMMMFFF", "MMMMFFF MMMMFFFF MMMMFFFF", "MMMFF MMMMFFF BMMMM" }, // 18 검은 파도
        new[] { "TF MFRR TMFR", "TFF TMR TMFFR", "TFR TMFR TTFR", "TMFF TMRR TMFFFRR", "TTF TMFFRR TTMMFR", "TFF TRR TMFFR", "TMR TMFFR TTFFR", "TMFR TMFFRR TTMFFR", "TMFRR TTMFFF TTMFRRR", "TMFF TMFRR BTRF" }, // 19 정예
        new[] { "MFFR TMF TMFR", "TR MMFFR TTR", "MMFFR TMFR TMFFRR", "TMFF TMFRR TTMFR", "TMFR TMMFFR TMMFFFRR", "TR TMFR TMMFR", "TFFR MMMFFR TTMFR", "TMFR TMFFRR TTMFFFR", "TMMFR TMMFFRR TTMFFFRR", "TMFR TMMFR BB" }, // 20 두 보스
    };

    // 다섯 웨이브마다 지구에서 더 먼 곳으로 간다
    public static readonly string[] MapNames = { "구름 위", "달", "외계 행성", "은하 끝" };

    public static int Map(int wave) => (wave - 1) * MapNames.Length / WaveCount;

    // 화면에는 "웨이브 1 스테이지 3"을 "1-3"으로 보여 준다
    public static string Label(int wave, int stage) => $"{wave}-{stage}";

    public static int WaveCount => waves.Length;

    // 스테이지 하나에 나오는 무리 수
    public static int Groups(int wave) => waves[wave - 1][0].Split(' ').Length;

    public static EnemyKind[] Enemies(int wave, int stage, int group) =>
        waves[wave - 1][stage - 1].Split(' ')[group - 1].Select(letter => (EnemyKind)"MRFTB".IndexOf(letter)).ToArray();

    public static bool HasBoss(int wave, int stage, int group) => Enemies(wave, stage, group).Contains(EnemyKind.Boss);

    // 웨이브마다 보스 스테이지에서 적의 체력과 공격력에 곱하는 수. 하나하나 깨 보며 맞췄다 (docs/Level_Design.md)
    static readonly float[] strengths =
    {
        1.32f, 2.6f, 3.1f, 3.85f, 3.6f,
        4.3f, 4.5f, 5.5f, 6.9f, 6.35f,
        6f, 7.4f, 6.2f, 6.85f, 6.2f,
        6.4f, 6.3f, 6.7f, 6.4f, 6.25f,
    };

    // 앞쪽은 적이 적어서 더 세게 한다. 적이 몰리는 5와 보스가 나오는 10은 낮춘다
    static readonly float[] stageStrengths = { 1.35f, 1.35f, 1.3f, 1.25f, 1.1f, 1.3f, 1.3f, 1.2f, 1.2f, 1f };

    // 웨이브 1은 처음 하는 사람을 위해 훨씬 약하게 시작한다
    public static float Power(int wave, int stage) =>
        strengths[wave - 1] * (wave == 1 ? 0.4f + 0.06f * stage : stageStrengths[stage - 1]);

    // 끝없는 모드는 쉬지 않고 계속 세진다
    public static float EndlessPower(int stage) => 0.6f + 0.1f * (stage - 1);
}
