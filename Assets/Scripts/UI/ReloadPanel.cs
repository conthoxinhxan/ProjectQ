using UnityEngine;
using UnityEngine.UI;

public class ReloadPanel : MonoBehaviour
{
    public Image LoadingPanel;

    void Start()
    {
        LoadingPanel.gameObject.SetActive(false);

    }

    public void OnStartReload()
    {
        LoadingPanel.gameObject.SetActive(true);
        LoadingPanel.fillAmount = 1;
    }

    public void Reloading(float value) // value = [0, 1] need run from 1 -> 0
    {
        LoadingPanel.fillAmount = 1 - value;
    }

    public void OnReloadDone()
    {
        LoadingPanel.gameObject.SetActive(false);
    }

    public void OnCancel()
    {
        LoadingPanel.gameObject.SetActive(false);
    }
}