using System;
using UnityEngine;
using UnityEngine.UI;

// 보관할 자리가 없으면, 있던 요정 한 명을 떠나보내야 새 요정이 들어온다.
public class FarewellPage : MonoBehaviour
{
    public CardRow cards;
    public Button back;
    public Button release;

    SaveData save;
    FairyData leaving;

    public void Connect(SaveData data, Action onReleased)
    {
        save = data;
        cards.Connect(fairy => { leaving = fairy; Refresh(); }, Refresh);
        back.onClick.AddListener(() => gameObject.SetActive(false));
        release.onClick.AddListener(() =>
        {
            save.fairies.Remove(leaving);
            onReleased();
        });
    }

    public void Open()
    {
        leaving = null;
        cards.pager.ToFirst();
        gameObject.SetActive(true);
        Refresh();
    }

    void Refresh()
    {
        cards.Show(save.fairies, f => f == leaving);
        Ui.Enable(release, leaving != null);
    }
}
