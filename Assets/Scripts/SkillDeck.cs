using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Random = UnityEngine.Random;

// 시간이 지나면 차는 팀 공용 코스트와, 손에 든 스킬 카드 3장.
public class SkillDeck : MonoBehaviour
{
    [Serializable]
    public class Card
    {
        public Button button;
        public Image blot;
        public Image drawing;
        public Text cost;
        public Text skillName;
        public Text owner;
        [NonSerialized] public Skill skill;
        [NonSerialized] public float dealt; // 카드를 받은 때
    }

    // 임시 값: 21번에서 맞춘다
    const float MaxCost = 10f;
    const float SecondsPerCost = 1.8f;
    const float StartCost = 3f;
    static readonly Key[] Keys = { Key.Digit1, Key.Digit2, Key.Digit3 };
    static readonly Key[] PadKeys = { Key.Numpad1, Key.Numpad2, Key.Numpad3 };

    const float StolenSeconds = 0.6f; // 보스가 코스트를 빼앗으면 숫자가 잠깐 커진다
    const float DealSeconds = 0.3f; // 두 번 눌러 새로 온 카드까지 쓰지 않게 잠깐 막는다

    public Card[] cards;
    public Image[] costStars;
    public Text costNumber;
    public GameObject hint; // 마우스를 올린 카드의 설명
    public Text hintText;
    public Sprite[] drawings; // 그림 이름이 스킬 id와 같다

    float cost = StartCost;
    float stolenUntil;
    Skill lastUsed;

    void Start()
    {
        foreach (var card in cards) card.button.onClick.AddListener(() => Use(card));
    }

    void Update()
    {
        cost = Mathf.Min(MaxCost, cost + Time.deltaTime / SecondsPerCost);
        costNumber.text = Mathf.FloorToInt(cost).ToString();
        costNumber.transform.localScale = Vector3.one * (1f + 0.8f * Mathf.Clamp01((stolenUntil - Time.time) / StolenSeconds));
        for (int i = 0; i < costStars.Length; i++) costStars[i].fillAmount = cost - i;

        foreach (var card in cards)
        {
            if (card.skill != null && Owner(card.skill) == null) card.skill = null; // 주인이 쓰러진 카드는 빠진다
            if (card.skill == null) Deal(card);
            Refresh(card);
        }

        var keyboard = Keyboard.current;
        for (int i = 0; i < cards.Length && keyboard != null && Time.timeScale > 0f; i++)
            if (keyboard[Keys[i]].wasPressedThisFrame || keyboard[PadKeys[i]].wasPressedThisFrame) Use(cards[i]);

        var pointed = Time.timeScale == 0f || Mouse.current == null ? null : cards.FirstOrDefault(c => c.skill != null
            && RectTransformUtility.RectangleContainsScreenPoint((RectTransform)c.button.transform, Mouse.current.position.ReadValue()));
        hint.SetActive(pointed != null);
        if (pointed != null) hintText.text = pointed.skill.description;
    }

    public void Steal(float amount)
    {
        cost = Mathf.Max(0f, cost - amount);
        stolenUntil = Time.time + StolenSeconds;
    }

    // 살아 있는 요정의 스킬 중, 손에 없는 것을 하나 뽑는다. 같은 스킬은 한 장으로 합쳐진다
    void Deal(Card card)
    {
        var waiting = Unit.Alive(true).Select(u => u.Skill).Where(s => s != null).Distinct()
            .Where(s => cards.All(c => c.skill != s)).ToList();
        if (waiting.Count > 1) waiting.Remove(lastUsed); // 방금 쓴 카드가 곧바로 돌아오지 않게
        if (waiting.Count == 0) return;
        card.skill = waiting[Random.Range(0, waiting.Count)];
        card.dealt = Time.unscaledTime;
    }

    // 같은 스킬을 가진 요정이 여럿이면 공격력이 높은 요정이 쓴다
    static Unit Owner(Skill skill) => Unit.Alive(true).Where(u => u.Skill == skill).OrderByDescending(u => u.Attack).FirstOrDefault();

    void Refresh(Card card)
    {
        card.button.gameObject.SetActive(card.skill != null);
        if (card.skill == null) return;

        var owner = Owner(card.skill);
        Ui.Enable(card.button, cost >= card.skill.cost && owner.CanCast());
        card.blot.color = Skills.RoleColors[(int)card.skill.role];
        card.drawing.sprite = drawings.First(d => d.name == card.skill.id);
        card.cost.text = card.skill.cost.ToString();
        card.skillName.text = card.skill.name;
        card.owner.text = owner.name;
    }

    void Use(Card card)
    {
        if (card.skill == null || Time.unscaledTime < card.dealt + DealSeconds) return;
        var owner = Owner(card.skill);
        if (owner == null || cost < card.skill.cost || !owner.CanCast()) return;
        cost -= card.skill.cost;
        owner.Cast();
        lastUsed = card.skill;
        card.skill = null;
    }
}
