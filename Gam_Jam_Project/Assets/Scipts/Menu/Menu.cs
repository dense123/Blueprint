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
    public InputActionReference pause;
    public bool isPaused;
    [SerializeField] Slider mouseSensitivitySlider;
    [SerializeField] TextMeshProUGUI mouseSensText;
    public float mouseSensitivity = 50f;
    

    private void Start()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1.0f;

        mouseSensitivitySlider.value = mouseSensitivity;
        mouseSensText.SetText(mouseSensitivity.ToString("0.00"));

        mouseSensitivitySlider.onValueChanged.AddListener((v) =>
        {
            mouseSensText.SetText(v.ToString("0.00"));
            mouseSensitivity = v;
        });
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
        SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
    public void OnApplicationPause(bool pause)
    {
        if (pauseMenu != null)
        {
            if (pause)
            {
                Cursor.lockState = CursorLockMode.None;
                Time.timeScale = 0f;
                isPaused = true;
                pauseMenu.SetActive(true);
            }
            else
            {
                Time.timeScale = 1f;
                isPaused = false;
                pauseMenu.SetActive(false);
            }
        }
    }

    private void OnEnable()
    {
        if (pauseMenu != null)
            pause.action.started += Pause;

    }

    private void OnDisable()
    {
        if (pauseMenu != null)
            pause.action.started -=  Pause;
    }
    private void Update()
    {
       
    }

    private void Pause(InputAction.CallbackContext obj)
    {
        Debug.Log("press pause");
        if (isPaused == false)
        {

            OnApplicationPause(true);
        }
        else
        {
            OnApplicationPause(false);
        }
        
    }

    public void OpenInstructions()
    {
        instructionsMenu.SetActive(true);
    }
    public void CloseInstructions()
    {
        instructionsMenu.SetActive(false);
    }
}
