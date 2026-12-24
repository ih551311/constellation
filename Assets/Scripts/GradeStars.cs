using UnityEngine;

// 등급만큼 켜지는 별 도장.
public class GradeStars : MonoBehaviour
{
    public GameObject[] stars;

    public void Show(int grade)
    {
        for (int i = 0; i < stars.Length; i++) stars[i].SetActive(i < grade);
    }
}
