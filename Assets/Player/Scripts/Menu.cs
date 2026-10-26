using NUnit;
using UnityEngine;

public class Menu : MonoBehaviour
{
    public GameObject menu;
    public GameObject controlsUI;
    public GameObject pointUI;

    public GameManager manager;
    public PlayerController player;


    void Start()
    {
        controlsUI.SetActive(false);
        pointUI.SetActive(false);
    }

    public void StartGame()
    {
        manager.LoadPlayer();

        if (player.level == 1)
        {
            player.level1Start();
        }
        else if (player.level == 2)
        {
            player.level2Start();
        }

        menu.SetActive(false);
        controlsUI.SetActive(true);
        pointUI.SetActive(true);
        
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void OpenMenu()
    {
        menu.SetActive(true);
        controlsUI.SetActive(false);
        pointUI.SetActive(false);
    }
}
