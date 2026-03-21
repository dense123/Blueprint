using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlueprintLinkToRectangle : MonoBehaviour
{

    // Get the size of the blueprint first
    // then size of the rectangle
    // use some math so when object is on vector2 of blueprint
    // rectangle will have that vector but multiplied by a fixed amount
    //
    // need to figure out formula
    //
    // both are squares, Rectangle is (5    ,   5)
    //                          bp is (0.9  ,   0.9).

    PlayerBlueprint playerBlueprint;

    [SerializeField] Transform Rectangle;
    [SerializeField] Transform BlueprintControl;
    Vector3 sizeOfDummyObject = new Vector3(0.17f, 0.17f, 1f);
    DummyCreatedObject lastCreated;

    public bool isEditing;
    bool previousIsEditing;

    private void Start()
    {
        if (playerBlueprint == null)
            playerBlueprint = GetComponentInParent<PlayerBlueprint>();
    }
    private void Update()
    {
        if (isEditing != previousIsEditing)
        {
            previousIsEditing = isEditing;
            lastCreated.is_created = isEditing;
        }
    }

    public void CreatesObject(GameObject dummyObject, GameObject realObject) 
    {
        GameObject dummy = Instantiate(dummyObject, BlueprintControl);
        dummy.transform.localScale = sizeOfDummyObject;
        dummy.transform.localPosition = Vector3.zero;

        GameObject realObj = Instantiate(realObject, Rectangle);
        realObj.GetComponent<BoxCollider>();
        realObj.transform.localScale = Vector3.one * 0.2f;

        dummy.GetComponent<DummyCreatedObject>().RectangleChild = realObj.transform;

        lastCreated = dummy.GetComponent<DummyCreatedObject>();
        isEditing = true;
    }

}
