using System.Collections.Generic;
using UnityEngine;

// 로비 밤하늘에 떠 있는 내 요정들. 자리는 씬에 놓인 요정 오브젝트를 옮겨서 바꾼다.
public class LobbyFairies : MonoBehaviour
{
    [SerializeField] float drift = 0.05f; // 위아래로 떠다니는 폭

    public Transform[] spots;

    Vector3[] homes;

    void Awake() => homes = System.Array.ConvertAll(spots, s => s.localPosition);

    // 자리보다 요정이 많으면 새로 만든 요정부터 보여준다
    public void Show(List<FairyData> fairies)
    {
        for (int i = 0; i < spots.Length; i++) spots[i].gameObject.SetActive(i < fairies.Count);
        for (int i = Mathf.Max(0, fairies.Count - spots.Length); i < fairies.Count; i++)
        {
            var spot = spots[i % spots.Length];
            Skills.PaintBody(spot, Skills.RoleColors[(int)fairies[i].role]);
            spot.GetComponentInChildren<ConstellationView>().Draw(fairies[i].constellation, fairies[i].lineColor);
        }
    }

    void Update()
    {
        // 저마다 다른 빠르기로 떠서 한 몸처럼 움직이지 않는다
        for (int i = 0; i < spots.Length; i++)
            spots[i].localPosition = homes[i] + Vector3.up * (drift * Mathf.Sin(Time.time * (0.9f + 0.07f * (i * 5 % 7)) + i * 2.4f));
    }
}
