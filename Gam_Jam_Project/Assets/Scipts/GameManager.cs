using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    

    [SerializeField] Transform player;
    public Transform PLAYER // cannot alter variable
    {
        get { return player; } private set { player = value; }    
    }

    [SerializeField] Menu menu;
    public Menu Menu { get => menu; private set => menu = value; }


    public TextMeshProUGUI UIText;
    private bool isTextDefault = true;

    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        if (menu == null)
            menu = GetComponent<Menu>();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isTextDefault && UIText.text != "Interact (E)") {
            UIText.SetText("Interact (E)");
        }
        player.GetComponent<PlayerFPS>().mouseSensitivity = menu.mouseSensitivity;
    }

    public void changeText(string text)
    {
        isTextDefault = false;
        UIText.SetText(text);
    }
    public void setDefaultInteractText(bool boolean) 
    { 
        isTextDefault = boolean;
    }
}
