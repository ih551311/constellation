using System;
using UnityEngine.UI;

// 상점. 코인으로 필름, 함께 출전하는 수, 보관 한도를 산다.
public class ShopPage : MenuPage
{
    public Button back;
    public Goods film;
    public Goods squad;
    public Goods storage;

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
        film.Show(Data.films, Economy.FilmPrice, Data.coins, true);
        squad.Show(Data.squadSize, Economy.SquadPrice(Data), Data.coins, Data.squadSize < Economy.MaxSquad);
        storage.Show(Data.storage, Economy.StoragePrice(Data), Data.coins, Data.storage < Economy.MaxStorage);
    }
}
