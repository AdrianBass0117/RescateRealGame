using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class LevelGoal : MonoBehaviour
{
    [Header("Textos de pantalla")]
    [SerializeField] private TMP_Text missionText;
    [SerializeField] private TMP_Text incompleteMissionText;
    [SerializeField] private TMP_Text victoryText;
    [SerializeField, Min(0.1f)] private float warningDuration = 3f;

    [Header("Victoria")]
    [SerializeField] private EnemyHealth[] enemiesToDefeat;
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private GameObject nextLevelButton;
    [SerializeField] private GameObject mainMenuButton;
    [SerializeField] private string nextLevelScene = "Nivel2";

    private bool hasWon;
    private int previousRemainingEnemies;
    private Coroutine warningCoroutine;

    private void Awake()
    {
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        if (nextLevelButton != null)
            nextLevelButton.SetActive(false);

        if (mainMenuButton != null)
            mainMenuButton.SetActive(false);

        if (incompleteMissionText != null)
            incompleteMissionText.gameObject.SetActive(false);

        if (missionText != null)
        {
            int enemyCount = enemiesToDefeat != null
                ? enemiesToDefeat.Length
                : 0;

            missionText.text = enemyCount == 1
                ? "MISIÓN\nDerrota al enemigo\nLlega a la meta"
                : $"MISIÓN\nDerrota a los {enemyCount} enemigos\nLlega a la meta";
        }

        if (victoryText == null)
            Debug.LogError("Asigna VictoryText en el componente LevelGoal.", this);

        if (missionText == null)
            Debug.LogError("Asigna MissionText en el componente LevelGoal.", this);

        if (incompleteMissionText == null)
            Debug.LogError("Asigna IncompleteMissionText en el componente LevelGoal.", this);
    }

    private void Start()
    {
        previousRemainingEnemies = CountRemainingEnemies();
    }

    private void Update()
    {
        int remainingEnemies = CountRemainingEnemies();

        if (!hasWon && remainingEnemies < previousRemainingEnemies)
            ShowEnemyProgressMessage(remainingEnemies);

        previousRemainingEnemies = remainingEnemies;

        if (hasWon &&
            !string.IsNullOrWhiteSpace(nextLevelScene) &&
            Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private int CountRemainingEnemies()
    {
        if (enemiesToDefeat == null)
            return 0;

        int remaining = 0;

        foreach (EnemyHealth enemy in enemiesToDefeat)
        {
            if (enemy != null)
                remaining++;
        }

        return remaining;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasWon || other.GetComponentInParent<PlayerMovement>() == null)
            return;

        int remainingEnemies = CountRemainingEnemies();

        if (remainingEnemies > 0)
        {
            ShowExitWarning(remainingEnemies);
            return;
        }

        if (victoryText == null)
            return;

        hasWon = true;

        if (warningCoroutine != null)
            StopCoroutine(warningCoroutine);

        if (incompleteMissionText != null)
            incompleteMissionText.gameObject.SetActive(false);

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

    private void ShowEnemyProgressMessage(int remainingEnemies)
    {
        if (remainingEnemies == 0)
        {
            ShowMessage("¡Todos los enemigos derrotados!\nVe a la meta.");
        }
        else if (remainingEnemies == 1)
        {
            ShowMessage("¡Enemigo derrotado!\nTe falta 1 enemigo.");
        }
        else
        {
            ShowMessage($"¡Enemigo derrotado!\nTe faltan {remainingEnemies} enemigos.");
        }
    }

    private void ShowExitWarning(int remainingEnemies)
    {
        if (remainingEnemies == 1)
            ShowMessage("¡Aún falta 1 enemigo!\nDerrótalo antes de salir.");
        else
            ShowMessage($"¡Aún faltan {remainingEnemies} enemigos!\nDerrótalos antes de salir.");
    }

    private void ShowMessage(string message)
    {
        if (incompleteMissionText == null)
            return;

        incompleteMissionText.text = message;
        incompleteMissionText.gameObject.SetActive(true);

        if (warningCoroutine != null)
            StopCoroutine(warningCoroutine);

        warningCoroutine = StartCoroutine(HideWarningAfterDelay());
    }

    private IEnumerator HideWarningAfterDelay()
    {
        yield return new WaitForSecondsRealtime(warningDuration);

        if (incompleteMissionText != null)
            incompleteMissionText.gameObject.SetActive(false);

        warningCoroutine = null;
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