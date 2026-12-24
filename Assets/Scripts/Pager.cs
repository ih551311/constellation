using System;
using UnityEngine;
using UnityEngine.UI;

// 이전, 다음 버튼과 쪽 번호. 한 쪽에 다 들어가면 숨는다.
public class Pager : MonoBehaviour
{
    public Button previous;
    public Button next;
    public Text number;

    int first;
    int perPage;

    public void Connect(int itemsPerPage, Action onTurn)
    {
        perPage = itemsPerPage;
        previous.onClick.AddListener(() => { first -= perPage; onTurn(); });
        next.onClick.AddListener(() => { first += perPage; onTurn(); });
    }

    // 지금 쪽의 첫 번호를 돌려준다
    public int Show(int total)
    {
        int pages = Mathf.Max(1, (total + perPage - 1) / perPage);
        first = Mathf.Clamp(first, 0, (pages - 1) * perPage);
        gameObject.SetActive(pages > 1);
        Ui.Enable(previous, first > 0);
        Ui.Enable(next, first + perPage < total);
        number.text = $"{first / perPage + 1} / {pages}";
        return first;
    }

    public void ToFirst() => first = 0;
}
