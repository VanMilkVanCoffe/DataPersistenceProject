using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartMenuUI : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private TextMeshProUGUI nameInputField;
    private string enteredName;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartButtonClicked()
    {
        SaveNameInput();
        SceneManager.LoadScene(1);
    }

    public void SaveNameInput()
    {
        string nameFromUI = nameInputField.text;
        if (string.IsNullOrEmpty(nameFromUI)) return;

        PersistentData.Instance.enteredName = nameFromUI;
    }
}
