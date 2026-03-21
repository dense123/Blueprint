using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BlueprintObject : Interactable
{
    //PlayerFPS playerFPS;
    ////public Transform playerTransform_FromInteraction;
    //Transform playerTransform;

    [SerializeField] Transform Rectangle;

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    protected override void Update()
    {
        //if (playerTransform == null)
        //    playerTransform = GameManager.instance.PLAYER;
        base.Update();
        if (transform.parent != null)
        {
            return;
        }
        else
        {
            if (isInteractedWith)
            {
                transform.SetParent(GameManager.instance.PLAYER, false);
                PlayerBlueprint player = GameManager.instance.PLAYER.AddComponent<PlayerBlueprint>();
                player.Blueprint = transform;
                Rectangle.SetParent(transform.parent);
                isHovering = false;
                GetComponent<BoxCollider>().enabled = false;
                GetComponent<BlueprintObject>().enabled = false;
                // play animation
            }
        }
    }
}
