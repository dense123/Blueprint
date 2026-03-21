using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PressurePlatePuz2 : MonoBehaviour
{
    public GameObject wrong;
    public GameObject correct;
    public Puzzle2 puz2;
    bool runOnce;
    // Start is called before the first frame update
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Block"))
        {
            if (!runOnce)
            {
                puz2.pressure1 = true;
                wrong.SetActive(false);
                correct.SetActive(true);
                AudioManager.instance.PlaySound("Correct");
                runOnce = true;
            }
        }
    }
}
