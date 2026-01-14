using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // Necesar pentru incarcarea scenelor

public class GameManager : MonoBehaviour
{
    // === ELEMENTE DE SCOR ===
    public TextMeshProUGUI textScorStanga;
    public TextMeshProUGUI textScorDreapta;
    public GameObject puc;

    // === ELEMENTE DE FINAL DE JOC ===
    public GameObject textCastigator;
    public GameObject butonRestart;
    public GameObject butonMeniu;

    public int scorMaxim = 5;

    int scorStanga = 0;
    int scorDreapta = 0;
    bool jocTerminat = false;

    // Functia chemata cand se da gol
    public void AmDatGol(bool eGolInStanga)
    {
        if (jocTerminat) return;

        if (eGolInStanga)
        {
            scorDreapta++;
            textScorDreapta.text = scorDreapta.ToString();
        }
        else
        {
            scorStanga++;
            textScorStanga.text = scorStanga.ToString();
        }

        // Verificam daca s-a terminat meciul
        if (scorStanga >= scorMaxim || scorDreapta >= scorMaxim)
        {
            TerminaJocul();
        }
        else
        {
            ResetPuc();
        }
    }

    void ResetPuc()
    {
        puc.transform.position = Vector3.zero;
        puc.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
    }

    void TerminaJocul()
    {
        jocTerminat = true;
        puc.GetComponent<Rigidbody2D>().velocity = Vector2.zero; // Oprim pucul

        // === LOGICA DE FREEZE (INGHETARE JUCATORI) ===

        // 1. Oprim jucatorii umani
        PlayerMovement[] jucatori = FindObjectsOfType<PlayerMovement>();
        foreach (PlayerMovement j in jucatori)
        {
            j.enabled = false; // Dezactiveaza controlul din taste
            if (j.GetComponent<Rigidbody2D>() != null)
                j.GetComponent<Rigidbody2D>().velocity = Vector2.zero; // Opreste alunecarea
        }

        // 2. Oprim bot-ul (daca exista in scena)
        BotMovement bot = FindObjectOfType<BotMovement>();
        if (bot != null)
        {
            bot.enabled = false; // Dezactiveaza "creierul" botului
            if (bot.GetComponent<Rigidbody2D>() != null)
                bot.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        }

        // === AFISARE INTERFATA FINAL ===
        textCastigator.SetActive(true);
        butonRestart.SetActive(true);
        butonMeniu.SetActive(true);

        // Scriem cine a castigat
        TextMeshProUGUI textMesaj = textCastigator.GetComponent<TextMeshProUGUI>();
        if (scorStanga > scorDreapta)
        {
            textMesaj.text = "ALBASTRU CÂȘTIGĂ!";
            textMesaj.color = Color.blue;
        }
        else
        {
            textMesaj.text = "ROȘU CÂȘTIGĂ!";
            textMesaj.color = Color.red;
        }
    }

    // Functia pentru Butonul RESTART
    public void RestartJoc()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Functia pentru Butonul MENIU (IESIRE)
    public void MergiLaMeniu()
    {
        SceneManager.LoadScene("Meniu");
    }
}