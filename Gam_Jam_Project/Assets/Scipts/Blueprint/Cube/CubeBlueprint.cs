using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeBlueprint : MonoBehaviour
{
    [SerializeField] GameObject RealCube;
    [SerializeField] GameObject DummyCube;
    [SerializeField] BlueprintLinkToRectangle link;



    private void OnMouseDown()
    {
        if (link != null)
        {
            //if (link.isCreated == false) // put limit of objects
                link.CreatesObject(DummyCube, RealCube);
        }

    }
}
