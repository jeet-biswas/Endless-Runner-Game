using UnityEngine;

public class Coin : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(50 * Time.deltaTime, 0, 0);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "player")
        {
            FindAnyObjectByType<Audiomanager>().PlaySound("Pickupcoin");
            Playermanager.numberofcoins += 1;
            Debug.Log("Coins: " + Playermanager.numberofcoins);
            Destroy(gameObject);
        }
    }
}
