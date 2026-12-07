
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [Header("Popup Panels")]
    public GameObject settingPopup;
    public GameObject musicPopup;
    public GameObject graphicPopup;
    public GameObject creditPopup;

    private void Start()
    {
        CloseAllPopups();
    }

    // OPEN SETTING
    public void OpenSetting()
    {
        CloseAllPopups();
        settingPopup.SetActive(true);
    }

    // OPEN MUSIC
    public void OpenMusic()
    {
        CloseAllPopups();
        musicPopup.SetActive(true);
    }

    // OPEN GRAPHIC
    public void OpenGraphic()
    {
        CloseAllPopups();
        graphicPopup.SetActive(true);
    }

    // OPEN CREDIT
    public void OpenCredit()
    {
        CloseAllPopups();
        creditPopup.SetActive(true);
    }

    // BACK TO SETTING
    public void BackToSetting()
    {
        CloseAllPopups();
        settingPopup.SetActive(true);
    }

    // CLOSE ALL POPUPS
    public void CloseAllPopups()
    {
        settingPopup.SetActive(false);
        musicPopup.SetActive(false);
        graphicPopup.SetActive(false);
        creditPopup.SetActive(false);
    }
}
