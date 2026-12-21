using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PersistentData : MonoBehaviour
{
    public static PersistentData Instance { get; private set; }
    public string enteredName;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(PersistentData.Instance);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Debug.Log("Escape pressed" + DateTime.Now);
            Application.Quit();
        }
    }
}
