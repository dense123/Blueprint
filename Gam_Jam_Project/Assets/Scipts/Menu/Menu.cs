using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class Menu : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject instructionsMenu;
    public bool isPaused;
    [SerializeField] Slider mouseSensitivitySlider;
    [SerializeField] TextMeshProUGUI mouseSensText;
    [HideInInspector]
    public float mouseSensitivity = 50f;
    public PlayerInput playerInput;


    private void Awake()
    {
        if(mouseSensitivitySlider != null)
            mouseSensitivitySlider.value = mouseSensitivity;
        pauseMenu.SetActive(SceneManager.GetActiveScene().buildIndex == 0);
        if (playerInput != null)
            playerInput.SwitchCurrentActionMap("Player");
    }

    private void Start()
    {
        
        instructionsMenu.SetActive(false);
        Time.timeScale = 1.0f;
        if (mouseSensitivitySlider != null)
        {
            mouseSensText.SetText(mouseSensitivity.ToString("0.00"));

            mouseSensitivitySlider.onValueChanged.AddListener((v) =>
            {
                mouseSensText.SetText(v.ToString("0.00"));
                mouseSensitivity = v;
            });
        }
    }

    public void Play()
    {
        SceneManager.LoadScene(1);
    }
    public void OnApplicationQuit()
    {
        Application.Quit();
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void PauseMenuActivate(bool pause)
    {
        if (pauseMenu != null && playerInput != null)
        {
            if (pause)
            {
                SwitchToUi();
                pauseMenu.SetActive(true);
                isPaused = true;
            }
            else
            {
                SwitchToPlayer();
                isPaused = false;
                pauseMenu.SetActive(false);
            }
        }
    }
    public void Pause(InputAction.CallbackContext obj)
    {
        PauseMenuActivate(!pauseMenu.activeSelf);        
    }

    public void OpenInstructions()
    {
        instructionsMenu.SetActive(true);

    }
    public void CloseInstructions()
    {
        instructionsMenu.SetActive(false);
    }

    void SwitchToUi()
    {
        playerInput.SwitchCurrentActionMap("UI");
        
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0f;
    }

    void SwitchToPlayer()
    {
        playerInput.SwitchCurrentActionMap("Player");
        Time.timeScale = 1f;
        CloseInstructions();
    }
}
