using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Puzzle2 : MonoBehaviour
{
    public Animator doorAnimator;
    public bool pressure1;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (pressure1)
        {
            doorAnimator.SetBool("isOpen", true);
        }
        else
        {
            doorAnimator.SetBool("isOpen", false);
        }
    }
}
