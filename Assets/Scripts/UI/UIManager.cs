using UnityEngine;

public class UIManager : MonoBehaviour
{
    public PlayerController Player;
    public ReloadPanel ReloadPanel;

    public static UIManager Instance => _instance;

    private static UIManager _instance;

    void Start()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}