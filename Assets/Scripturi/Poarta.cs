using UnityEngine;

public class Poarta : MonoBehaviour
{
    public bool ePoartaStanga; // Bifeaza asta doar la poarta din Stanga
    public GameManager manager; // Legatura cu seful

    void OnTriggerEnter2D(Collider2D other)
    {
        // Daca intra PUCUL (si are eticheta "Puck")
        if (other.CompareTag("Puck"))
        {
            manager.AmDatGol(ePoartaStanga);
        }
    }
}