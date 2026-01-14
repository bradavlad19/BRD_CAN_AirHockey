using UnityEngine;

public class BotMovement : MonoBehaviour
{
    public float viteza = 5f;
    public Transform puc;
    public float limitaStanga = 0.5f;

    private Rigidbody2D rb;
    private float offsetRandomY; // Eroarea de pozitionare
    private float timpUrmatoareaSchimbare;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // 1. La fiecare 0.5 secunde, botul isi schimba "parerea" despre unde e pucul
        // Asta il face sa nu fie perfect si sa para ca are miscari random
        if (Time.time > timpUrmatoareaSchimbare)
        {
            offsetRandomY = Random.Range(-1.5f, 1.5f); // Botul va tinti putin mai sus sau mai jos
            timpUrmatoareaSchimbare = Time.time + Random.Range(0.2f, 0.6f);
        }

        // 2. Calculam pozitia tinta cu eroarea random adaugata
        float tintaY = puc.position.y + offsetRandomY;
        float tintaX = puc.position.x;

        // 3. Mentinem limita de teren (sa nu treaca la tine)
        if (tintaX < limitaStanga) tintaX = limitaStanga + 2f;

        // 4. Miscare fluida spre tinta
        Vector2 pozitieTinta = new Vector2(tintaX, tintaY);
        Vector2 miscare = Vector2.MoveTowards(transform.position, pozitieTinta, viteza * Time.fixedDeltaTime);

        rb.MovePosition(miscare);
    }
}