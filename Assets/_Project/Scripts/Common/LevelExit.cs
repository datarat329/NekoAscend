using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

/// <summary>
/// Meta del nivel (ascensor / terminal). Al tocarla: detiene al enemigo y muestra "NIVEL COMPLETADO".
/// Ruta: Assets/_Project/Scripts/Common/LevelExit.cs
/// El objeto necesita un Collider2D con Is Trigger activado.
/// </summary>
public class LevelExit : MonoBehaviour
{
    [Tooltip("Nombre de la siguiente escena (debe estar en Build Settings). Vacío = solo muestra el mensaje")]
    public string nextSceneName = "";
    public float loadDelay = 3f;
    public UnityEvent onLevelComplete;

    bool done;
    float startTime;
    float completionTime;

    void Start()
    {
        startTime = Time.time;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (done) return;

        GameObject go = other.attachedRigidbody != null ? other.attachedRigidbody.gameObject : other.gameObject;
        if (!go.CompareTag("Player")) return;

        done = true;
        completionTime = Time.time - startTime;

        foreach (var enemy in FindObjectsByType<ChaserEnemy>(FindObjectsSortMode.None))
            enemy.Deactivate();

        onLevelComplete?.Invoke();

        if (!string.IsNullOrEmpty(nextSceneName))
            Invoke(nameof(LoadNext), loadDelay);
    }

    void LoadNext()
    {
        SceneManager.LoadScene(nextSceneName);
    }

    // Mensaje simple en pantalla (no necesita Canvas)
    void OnGUI()
    {
        if (!done) return;

        var big = new GUIStyle(GUI.skin.label)
        {
            fontSize = 48,
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        big.normal.textColor = new Color(0f, 0.9f, 1f);

        var small = new GUIStyle(big) { fontSize = 24 };

        float w = Screen.width;
        float h = Screen.height;

        GUI.Label(new Rect(0, h * 0.3f, w, 80), "¡NIVEL COMPLETADO!", big);
        GUI.Label(new Rect(0, h * 0.3f + 80, w, 40), "Tiempo: " + completionTime.ToString("F1") + " s", small);

        if (GUI.Button(new Rect(w / 2f - 100, h * 0.3f + 140, 200, 50), "Reiniciar nivel"))
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
