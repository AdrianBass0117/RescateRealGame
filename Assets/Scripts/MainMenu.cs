using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void OpenLevelSelection()
    {
        LoadScene("SeleccionNivel");
    }

    public void LoadLevel1()
    {
        LoadScene("Nivel1");
    }

    public void LoadLevel2()
    {
        LoadScene("Nivel2");
    }

    public void ReturnToMainMenu()
    {
        LoadScene("MenuPrincipal");
    }

    private void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}