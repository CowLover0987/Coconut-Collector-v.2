using System.Collections;
using UnityEngine;

public class FuitPoints : MonoBehaviour
{
    public PlayerController player;
    public GameObject LevelCompletePopUp;

    private void Start()
    {
        LevelCompletePopUp.SetActive(false);
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player.PointCollected();

            if (player.points <= 50)
            {
                if (player.level !=2)
                { 
                    player.level2Start();
                    player.points = 0;
                }
                StartCoroutine(ShowSavedPopUp());
            }

            Destroy(gameObject);
        }
    }

    IEnumerator ShowSavedPopUp()
    {
        LevelCompletePopUp.SetActive(true);
        yield return new WaitForSeconds(2f);
        LevelCompletePopUp.SetActive(false);
    }
}
