using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Win : MonoBehaviour
{
    public bool win;
    
    public GameObject winText;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            win = true;
            if(win)
            {
                winText.SetActive(true);
                //SoundScript.instance.PlayWin();
                AudioManager.instance.PlaySound("Correct");
            }
        }
        
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
