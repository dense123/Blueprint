using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundScript : MonoBehaviour
{
    public AudioSource win;
    public AudioSource correct;
    public AudioSource footStepts;
    public AudioSource BGM;
    public static SoundScript instance;
    // Start is called before the first frame update
    void Start()
    {
        instance = this;
        if (BGM != null)
        {
            BGM.Play();
        }
    }

    //public void PlayWin()
    //{
    //    win.Play();
    //}

    //public void PlayCorrect()
    //{
    //    correct.Play();
    //}

    //public void PlayFoot(bool canPlay)
    //{
    //    if (canPlay)
    //    {
    //        if (!footStepts.isPlaying)
    //        {
    //            footStepts.Play();
    //        }
    //    }
    //    else
    //        footStepts.Stop();
    //}



    // Update is called once per frame
    void Update()
    {
        
    }
}
