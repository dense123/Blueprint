using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Outline))]
public class Interactable : MonoBehaviour
{

    public bool isHovering = false;
    protected bool isTextDisplayed = false;
    public bool isInteractedWith = false;
    float textHeight = 0.8f;
    Outline outline;

    // Start is called before the first frame update
    protected virtual void Start()
    {
        outline = GetComponent<Outline>();
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if (isInteractedWith)
        {
            EnableOutlineObject();
            SetOutlineColor(Color.red);
            Interact();
        }
    }

    protected virtual void Interact()
    {

    }

    public void EnableOutlineObject()
    {
        outline.enabled = true;
    }
    public void DisableOutlineObject()
    {

        SetOutlineColor(Color.white);
        outline.enabled = false;
    }

    public void SetOutlineColor(Color color)
    {
        outline.OutlineColor = color;
    }
}
