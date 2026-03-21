using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CreatedObjects : Interactable
{
    //[SerializeField] TextMeshPro textPrefab;
    //public TextMeshPro newText;
    //[HideInInspector] 
    public bool isMovingInBlueprint = true;
    bool runOnce;
    Rigidbody rb;

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    protected override void Update()
    {
        if (isMovingInBlueprint)
        {
            rb.velocity = Vector3.zero;
            transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y, 0.9f);
            EnableOutlineObject();
            SetOutlineColor(Color.green);
            return;
        }
        else
        {
            if (runOnce == false)
            {
                rb.freezeRotation = false;
                rb.useGravity = true;
                DisableOutlineObject();
                runOnce = true;
            }
        }

        base.Update();
    }
}
