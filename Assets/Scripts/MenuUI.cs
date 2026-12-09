using UnityEngine;
using TMPro;
 
public class MenuUI : MonoBehaviour
{
    public TMP_Text uidText;
 
    void Start()
    {
        uidText.text = AuthManager.Name;
        DummyAnalytics.Init(AuthManager.Uid, AuthManager.IdToken);       // MenuUI.cs 의 Start 안에 추가
    }
 
    public void Logout() { AuthManager.Logout(); }       // 로그아웃 버튼
}
