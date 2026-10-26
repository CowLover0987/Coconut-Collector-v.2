using NUnit.Framework.Interfaces;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Add this using statement if ItemDatabase is in a namespace
// using YourNamespace; 

public class GameManager : MonoBehaviour
{
    public PlayerController player;
    public GameObject savedPopUp;

    private void Start()
    {
        savedPopUp.SetActive(false);
    }

    public void SavePlayer()
    {
        print("Saveing...");
        SaveSystem.SavePlayer(player);
        print("Saved");
        StartCoroutine(ShowSavedPopUp());
    }

    public void LoadPlayer()
    {
        PlayerData data = SaveSystem.LoadPlayer();
        print("Loading...");

        // --- PLAYER STATS ---
        player.level = data.level;
        player.isMuted = data.isMuted;

        print("Player Stats Loaded");
    }

    IEnumerator ShowSavedPopUp()
    {
        savedPopUp.SetActive(true);
        yield return new WaitForSeconds(2f);
        savedPopUp.SetActive(false);
    }
}