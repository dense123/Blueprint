using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pressurePlate2 : MonoBehaviour
{
    public puzzle puz1;
    public GameObject wrong;
    public GameObject correct;
    bool runOnce;
    // Start is called before the first frame update
    private void OnCollisionStay(Collision collision)
    {
        
        if (collision.gameObject.CompareTag("Block"))
        {
            if (!runOnce)
            {
                puz1.pressure2 = true;
                wrong.SetActive(false);
                correct.SetActive(true);
                //SoundScript.instance.PlayCorrect();
                AudioManager.instance.PlaySound("Correct");
                runOnce = true;
            }
        }
    }
}
