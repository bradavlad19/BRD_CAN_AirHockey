using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public bool isPlayer1; // Bifezi asta doar pentru Jucatorul din Stanga
    public float viteza = 10f; // Viteza de miscare
    public Rigidbody2D rb; // Motorul fizic

    // 1. AICI DEFINIM VARIABILELE PENTRU LIMITĂ (CUSCA)
    float xMin, xMax, yMin, yMax;

    // 2. AICI LE DAM VALOARE CÂND ÎNCEPE JOCUL
    void Start()
    {
        // === UPDATE: AM PUS LIMITELE PENTRU MASA MARE ===
        // Bazat pe poza ta unde erai la -9.8, am pus -9.5 ca sa fie sigur
        yMin = -9.5f;
        yMax = 9.5f;

        if (isPlayer1) // ALBASTRU (Stanga)
        {
            xMin = -16f;  // Am marit marginea din stanga (era -10)
            xMax = -0.5f; // Centrul ramane la fel
        }
        else // ROSU (Dreapta)
        {
            xMin = 0.5f;  // Centrul ramane la fel
            xMax = 16f;   // Am marit marginea din dreapta (era 10)
        }
    }

    float miscareX;
    float miscareY;

    void Update() // Aici citim tastele SI aplicam limitele
    {
        miscareX = 0;
        miscareY = 0;

        if (isPlayer1)
        {
            if (Input.GetKey(KeyCode.W)) miscareY = 1;
            if (Input.GetKey(KeyCode.S)) miscareY = -1;
            if (Input.GetKey(KeyCode.A)) miscareX = -1;
            if (Input.GetKey(KeyCode.D)) miscareX = 1;
        }
        else
        {
            if (Input.GetKey(KeyCode.UpArrow)) miscareY = 1;
            if (Input.GetKey(KeyCode.DownArrow)) miscareY = -1;
            if (Input.GetKey(KeyCode.LeftArrow)) miscareX = -1;
            if (Input.GetKey(KeyCode.RightArrow)) miscareX = 1;
        }

        // 3. AICI ESTE SECRETUL: CLAMP (LIMITAREA)
        // Luam pozitia curenta
        float xActual = transform.position.x;
        float yActual = transform.position.y;

        // O "taiem" matematic daca depaseste limitele setate in Start()
        float xBlocat = Mathf.Clamp(xActual, xMin, xMax);
        float yBlocat = Mathf.Clamp(yActual, yMin, yMax);

        // Fortam jucatorul sa ramana la coordonatele permise
        transform.position = new Vector2(xBlocat, yBlocat);
    }

    void FixedUpdate() // Aici aplicam miscarea fizica
    {
        rb.velocity = new Vector2(miscareX * viteza, miscareY * viteza);
    }
}