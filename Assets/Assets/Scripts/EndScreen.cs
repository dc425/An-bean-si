using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class EndScreen : MonoBehaviour
{
    public static EndScreen Instance { get; private set; }

    public GameObject panel;
    public TMP_Text message;
    public PlayerInput playerInput;

    private bool ended;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        panel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (ended && Keyboard.current.rKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Show(string text)
    {
        if (ended) return;
        ended = true;

        message.text = text + "\n\nPress R to restart";
        panel.SetActive(true);
        playerInput.enabled = false;
        Time.timeScale = 0f;
        AudioListener.pause = true;
    }
}