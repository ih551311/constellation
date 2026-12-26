using UnityEngine;

// 코인으로 얻고 쓰는 것의 값. 모두 임시 값이고 21번에서 맞춘다.
public static class Economy
{
    public const int FilmPrice = 100;
    public const int MaxSquad = 8;
    public const int StorageStep = 2;
    public const int MaxStorage = 30;
    public const int MaxLevel = 20;
    public const float LevelBonus = 0.1f; // 강화 한 단계마다 태어날 때 수치의 10%

    // 보석으로 사는 것
    public const int GuardGems = 5;
    public const int RerollGems = 10;
    public const int LineColorGems = 5;

    static readonly int[] SquadPrices = { 200, 500, 1000, 1800, 3000, 5000, 8000 };
    static readonly int[] KillCoins = { 8, 9, 6, 20, 200 }; // 근접형, 원거리형, 빠른 적, 단단한 적, 보스

    public static int SquadPrice(SaveData save) => SquadPrices[Mathf.Clamp(save.squadSize - 1, 0, SquadPrices.Length - 1)];

    public static int StoragePrice(SaveData save) => 200 + 100 * ((save.storage - SaveData.FirstStorage) / StorageStep);

    public static int UpgradePrice(int level) => 45 * (level + 1);

    public static int Kill(EnemyKind kind, float power) => Mathf.RoundToInt(KillCoins[(int)kind] * power);

    // 뒤쪽 웨이브일수록 더 준다
    public static int StageClear(int stage, int wave) => Mathf.RoundToInt((20 + 10 * stage) * (1f + 0.2f * (wave - 1)));

    // 요정도 필름도 없고 코인도 모자라면 더 할 수 있는 것이 없으므로 필름을 하나 준다
    public static bool GiveFreeFilm(SaveData save)
    {
        if (save.fairies.Count > 0 || save.films > 0 || save.coins >= FilmPrice || StarPhoto.Load() != null) return false;
        save.films = 1;
        save.Save();
        return true;
    }
}
