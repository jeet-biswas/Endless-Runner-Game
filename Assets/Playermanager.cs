using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Playermanager : MonoBehaviour
{
    public static bool gameover;
    public GameObject gameoverpanel;
    public static bool isgamestarted;
    public GameObject startingtext;
    public static int numberofcoins;
    public TMP_Text cointext;
    

     
     

    void Start()
    {
        gameover = false;
        isgamestarted = false;

        // 🧩 Hide the Game Over panel when the game starts
        gameoverpanel.SetActive(false);
  
        // 🕐 Make sure time scale is normal (not frozen)
        Time.timeScale = 1;
        numberofcoins = 0;
    }

    void Update()
    {
        if (gameover)
        {
            // ⏸ Pause the game and show UI
            Time.timeScale = 0;
            gameoverpanel.SetActive(true);
        }
        cointext.text = "Coins: " + numberofcoins;
        if (SwipeManager.tap)
        {
            isgamestarted = true;
            Destroy(startingtext); 
        }
    }
}
