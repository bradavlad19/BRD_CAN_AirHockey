using UnityEngine;
using UnityEngine.SceneManagement; // Obligatoriu pentru schimbarea scenelor

public class MeniuController : MonoBehaviour
{
    public GameObject panouInfo; // Aici tragi panoul cu autorii din Inspector

    // Functia pentru Butonul: JOC VS BOT
    public void StartJocBot()
    {
        Debug.Log("Pornim meciul cu Botul!");
        // Incarca scena nou creata pentru AI
        SceneManager.LoadScene("Game_Bot");
    }

    // Functia pentru Butonul: JOC 1 vs 1
    public void StartJoc1v1()
    {
        Debug.Log("Am apasat: Start Joc 1v1");
        // Incarca scena originala de hockey
        SceneManager.LoadScene("Game");
    }

    // Functia pentru Butonul Autori: Deschide panoul
    public void ArataInfo()
    {
        panouInfo.SetActive(true);
    }

    // Functia pentru Butonul X: Inchide panoul
    public void InchideInfo()
    {
        panouInfo.SetActive(false);
    }

    // Functia pentru Butonul Iesire (Inchide aplicatia)
    public void IesireJoc()
    {
        Application.Quit();
        Debug.Log("Jocul s-a inchis!");
    }
}