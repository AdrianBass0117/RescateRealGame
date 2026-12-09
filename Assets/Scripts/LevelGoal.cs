using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class LevelGoal : MonoBehaviour
{
    [SerializeField] private TMP_Text victoryText;
    [SerializeField] private EnemyHealth[] enemiesToDefeat;
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private GameObject nextLevelButton;
    [SerializeField] private GameObject mainMenuButton;
    [SerializeField] private string nextLevelScene = "Nivel2";

    private bool hasWon;

    private void Awake()
    {
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        if (nextLevelButton != null)
            nextLevelButton.SetActive(false);

        if (mainMenuButton != null)
            mainMenuButton.SetActive(false);

        if (victoryText == null)
            Debug.LogError("Asigna VictoryText en el componente LevelGoal.", this);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasWon || other.GetComponentInParent<PlayerMovement>() == null)
            return;

        if (enemiesToDefeat != null)
        {
            foreach (EnemyHealth enemy in enemiesToDefeat)
            {
                if (enemy != null)
                {
                    Debug.Log("Derrota a todos los enemigos antes de llegar a la salida.");
                    return;
                }
            }
        }

        if (victoryText == null)
            return;

        hasWon = true;
        Time.timeScale = 0f;

        bool hasNextLevel = !string.IsNullOrWhiteSpace(nextLevelScene);
        victoryText.text = hasNextLevel
            ? "¡NIVEL COMPLETADO!"
            : "¡FELICIDADES!\nHas completado Rescate Real.";

        if (nextLevelButton != null)
            nextLevelButton.SetActive(hasNextLevel);

        if (mainMenuButton != null)
            mainMenuButton.SetActive(true);

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);
        else
            victoryText.gameObject.SetActive(true);
    }

    private void Update()
    {
        if (hasWon &&
        !string.IsNullOrWhiteSpace(nextLevelScene) &&
        Keyboard.current != null &&
        Keyboard.current.rKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void GoToNextLevel()
    {
        if (string.IsNullOrWhiteSpace(nextLevelScene))
        {
            Debug.LogError("No hay una siguiente escena asignada.", this);
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(nextLevelScene);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal");
    }
}