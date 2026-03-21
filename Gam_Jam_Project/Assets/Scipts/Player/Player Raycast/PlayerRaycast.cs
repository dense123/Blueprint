using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRaycast : MonoBehaviour
{

    [SerializeField] float raycastingDistance;
    static string INTERACTABLE_LAYER = "Interactable";

    RaycastHit hit;
    public Interactable lastHitCollider;
    [SerializeField] float rayVerticalOffset;
    public bool isAbleToInteract = true;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (!isAbleToInteract)
        {
            return;
        }

        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, raycastingDistance))
        {
            //Debug.Log(hit.collider.gameObject);
            if (hit.collider.GetComponent<Interactable>())
            {
                Interactable newObject = hit.collider.GetComponent<Interactable>();
                if (lastHitCollider != null && newObject != lastHitCollider)
                {
                    lastHitCollider.DisableOutlineObject();
                    //DisableCurrentCollider();  
                }

                SetNewCollider(newObject);

            }
            else
            {
                // once it isnt hovering over the object
                DisableCurrentCollider();
            }
        }
        else
        {
            DisableCurrentCollider();
        }

        Debug.DrawRay(Camera.main.transform.position, Camera.main.transform.forward * raycastingDistance, Color.red);
    }

    private void SetNewCollider(Interactable newObject)
    {
        lastHitCollider = newObject;
        lastHitCollider.isHovering = true;
        lastHitCollider.EnableOutlineObject();
    }

    private void DisableCurrentCollider()
    {
        if (lastHitCollider)
        {
            lastHitCollider.isHovering = false;
            lastHitCollider.DisableOutlineObject();
            lastHitCollider = null;
        }
    }
}
