using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// 누를 때마다 요정을 늘어놓는 순서를 바꾼다. 고른 순서는 모든 화면이 같이 쓴다.
public class SortButton : MonoBehaviour
{
    static readonly string[] Names = { "만든 순", "등급순", "강화순" };

    static int order;

    public Button button;
    public Text label;

    public void Connect(Action onChange) => button.onClick.AddListener(() =>
    {
        order = (order + 1) % Names.Length;
        onChange();
    });

    public List<FairyData> Sorted(List<FairyData> fairies)
    {
        label.text = Names[order];
        int Levels(FairyData f) => f.healthLevel + f.attackLevel;
        if (order == 1) return fairies.OrderByDescending(f => f.grade).ThenByDescending(Levels).ToList();
        if (order == 2) return fairies.OrderByDescending(Levels).ThenByDescending(f => f.grade).ToList();
        return fairies.ToList();
    }
}
