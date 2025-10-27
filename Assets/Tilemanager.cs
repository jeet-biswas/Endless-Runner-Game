using UnityEngine;

public class Tilemanager : MonoBehaviour
{
    public GameObject[] tileprefabs;
    public float zspawn = 0;
    public float tilelength = 20;
    public int numberoftile = 5;
    // Start is called once before the first exec
    // ution of Update after the MonoBehaviour is created
    void Start()
    {
       for(int i =0; i < numberoftile; i++ )
        {
            spawntile(Random.Range(0, tileprefabs.Length));
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void spawntile(int tileindex)
    {
        Instantiate(tileprefabs[tileindex], transform.forward * zspawn, transform.rotation);
        zspawn += tilelength;
    }
}
