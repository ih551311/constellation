using UnityEditor;
using UnityEngine;

// 별자리 완성 조건이 맞게 계산되는지 검사한다. 틀리면 콘솔에 오류가 뜬다.
public static class StarPhotoCheck
{
    [MenuItem("별자리/완성 조건 검사 (시험용)")]
    static void Run()
    {
        Expect("선 없음", 0, false);
        Expect("선 하나", 2, true, (0, 1));
        Expect("세 별이 한 줄", 3, true, (0, 1), (1, 2));
        Expect("같은 선을 거꾸로 다시 그음", 2, true, (0, 1), (1, 0));
        Expect("떨어진 두 조각", 4, false, (0, 1), (2, 3));
        Expect("나중에 이어진 두 조각", 4, true, (0, 1), (2, 3), (3, 1));
        Expect("고리 두 개가 떨어짐", 6, false, (0, 1), (1, 2), (2, 0), (3, 4), (4, 5), (5, 3));
        Debug.Log("완성 조건 검사 끝");
    }

    [MenuItem("별자리/저장된 사진 지우기 (시험용)")]
    static void DeletePhoto() => StarPhoto.Delete();

    static void Expect(string name, int linkedStars, bool oneGroup, params (int a, int b)[] links)
    {
        var photo = new StarPhoto();
        foreach (var (a, b) in links) photo.Link(a, b);
        Debug.Assert(photo.LinkedStars().Count == linkedStars && photo.IsOneGroup() == oneGroup,
            $"{name}: 이은 별 {photo.LinkedStars().Count}, 한 덩어리 {photo.IsOneGroup()}");
    }
}
