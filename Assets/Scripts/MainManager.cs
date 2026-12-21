using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainManager : MonoBehaviour
{
    public Brick BrickPrefab;
    public int LineCount = 6;
    public Rigidbody Ball;

    public Text ScoreText;
    public GameObject GameOverText;

    private bool m_Started = false;
    private int m_Points;

    private bool m_GameOver = false;

    public Text BestScoreText;

    // MIGRATED: InputAction replaces Input.GetKeyDown(KeyCode.Space)
    private InputAction m_LaunchAction;

    // MIGRATED: bind the Space key as a button action
    void Awake()
    {
        m_LaunchAction = new InputAction("Launch", InputActionType.Button, "<Keyboard>/space");
        LoadScore();
    }

    // MIGRATED: enable the action while the component is active
    void OnEnable()
    {
        m_LaunchAction.Enable();
    }

    // MIGRATED: disable the action when the component is inactive
    void OnDisable()
    {
        m_LaunchAction.Disable();
    }

    // Start is called before the first frame update
    void Start()
    {
        const float step = 0.6f;
        int perLine = Mathf.FloorToInt(4.0f / step);

        int[] pointCountArray = new[] { 1, 1, 2, 2, 5, 5 };
        for (int i = 0; i < LineCount; ++i)
        {
            for (int x = 0; x < perLine; ++x)
            {
                Vector3 position = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                var brick = Instantiate(BrickPrefab, position, Quaternion.identity);
                brick.PointValue = pointCountArray[i];
                brick.onDestroyed.AddListener(AddPoint);
            }
        }
    }

    private void Update()
    {
        if (!m_Started)
        {
            if (m_LaunchAction.WasPressedThisFrame()) // MIGRATED: was Input.GetKeyDown(KeyCode.Space)
            {
                m_Started = true;
                float randomDirection = Random.Range(-1.0f, 1.0f);
                Vector3 forceDir = new Vector3(randomDirection, 1, 0);
                forceDir.Normalize();

                Ball.transform.SetParent(null);
                Ball.AddForce(forceDir * 2.0f, ForceMode.VelocityChange);
            }
        }
        else if (m_GameOver)
        {
            if (m_LaunchAction.WasPressedThisFrame()) // MIGRATED: was Input.GetKeyDown(KeyCode.Space)
            {
                SaveScore();
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    void AddPoint(int point)
    {
        m_Points += point;
        ScoreText.text = $"Score : {m_Points}";
    }

    void UpdateBestScoreUI(Save save)
    {
        BestScoreText.text = $"Best Score : {save.player ?? "Name"} : {save.score}";
    }

    private class Save
    {
        public int score;
        public string player;
    }

    public void GameOver()
    {
        m_GameOver = true;
        GameOverText.SetActive(true);
        SaveScore();
    }

    private string GetSavePath()
    {
        return Path.Combine(GetSaveDirectory(), "score_save.json");
    }

    // Built-in Unity WebGL function that flushes IDBFS to IndexedDB
    [DllImport("__Internal")]
    private static extern void JS_FileSystem_Sync();

    private string GetSaveDirectory()
    {
        string dir =
#if UNITY_WEBGL && !UNITY_EDITOR
        Path.Combine("/idbfs", "DataPersistentProject_Save")
#else
        Application.persistentDataPath
#endif
        ;

        if (Directory.Exists(dir) == false) Directory.CreateDirectory(dir);
        
         return dir;
    }

    private Save GetLastSave()
    {
        string savePath = GetSavePath();
        if (string.IsNullOrEmpty(savePath)
            || File.Exists(savePath) == false) return null;

        string jsonContents = File.ReadAllText(savePath);
        return JsonUtility.FromJson<Save>(jsonContents);
    }

    private void LoadScore()
    {
        var lastSave = GetLastSave();
        Save saveToShow = lastSave ?? new Save() { score = 0 };

        UpdateBestScoreUI(saveToShow);
    }

    private void SaveScore()
    {
        var lastSave = GetLastSave();
        // Check if performed better
        if (lastSave != null && lastSave.score > m_Points) return;

        Save newSave = new Save();
        newSave.player = PersistentData.Instance?.enteredName ?? "testingInEditor";
        newSave.score = m_Points;

        try
        {
            string jsonContent = JsonUtility.ToJson(newSave);
            File.WriteAllText(GetSavePath(), jsonContent);


#if UNITY_WEBGL && !UNITY_EDITOR
            JS_FileSystem_Sync();
#endif
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"Save failed: {e.Message}");
        }
    }
}
