using System;
using UnityEngine;
using UnityEngine.UI;

// 상점. 코인으로 필름, 함께 출전하는 수, 보관 한도를 산다.
public class ShopPage : MenuPage
{
    public Goods film;
    public Goods squad;
    public Goods storage;
    public GameObject noFilm; // 필름이 없을 때

    protected override void Connect()
    {
        back.onClick.AddListener(() => menu.Show(MainMenu.Page.Lobby));
        Sell(film, () => Economy.FilmPrice, () => Data.films++);
        Sell(squad, () => Economy.SquadPrice(Data), () => Data.squadSize++);
        Sell(storage, () => Economy.StoragePrice(Data), () => Data.storage += Economy.StorageStep);
    }

    void Sell(Goods goods, Func<int> price, Action give) => goods.buy.button.onClick.AddListener(() =>
    {
        Data.coins -= price();
        give();
        menu.SaveAndRefresh();
    });

    public override void Refresh()
    {
        noFilm.SetActive(Data.films == 0);
        film.Show(Data.films, Economy.FilmPrice, Data.coins, true);
        squad.Show(Data.squadSize, Economy.SquadPrice(Data), Data.coins, Data.squadSize < Economy.MaxSquad);
        storage.Show(Data.storage, Economy.StoragePrice(Data), Data.coins, Data.storage < Economy.MaxStorage);
    }
}
