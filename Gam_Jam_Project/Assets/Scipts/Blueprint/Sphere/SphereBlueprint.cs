using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SphereBlueprint : MonoBehaviour 
{

    [SerializeField] GameObject RealSphere;
    [SerializeField] GameObject DummySphere;
    [SerializeField] BlueprintLinkToRectangle link;

    

    private void OnMouseDown()
    {
        if (link != null) 
        {
            //if(link.isCreated == false)
                link.CreatesObject(DummySphere, RealSphere);
        }

    }
}
