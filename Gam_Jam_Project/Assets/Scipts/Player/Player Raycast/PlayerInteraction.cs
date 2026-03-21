using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;

public class PlayerInteraction : MonoBehaviour
{

    [SerializeField] PlayerRaycast playerRaycast;
    [SerializeField] PlayerFPS playerFPS;
    [SerializeField] TextMeshProUGUI interactText;
    float distanceAwayFromCreatedObject = 6f;
    static GameObject interactedTarget; // will store the created gameobject

    // Start is called before the first frame update
    void Start()
    {
        if(playerRaycast == null) 
            playerRaycast.GetComponent<PlayerRaycast>();
        if(playerFPS == null)
            playerFPS = GetComponent<PlayerFPS>();    
    }

    // Update is called once per frame
    void Update()
    {
        if (interactedTarget == null)
        {
            if (playerRaycast.lastHitCollider != null)
            {
                interactText.gameObject.SetActive(true); 
            }
            else
            {
                interactText.gameObject.SetActive(false);
            }
        }

        if (interactedTarget != null)
        {
            if ((transform.position - interactedTarget.transform.position).magnitude > distanceAwayFromCreatedObject)
            {
                deselectMethod();
            }

            if (interactedTarget.CompareTag("Blueprint"))
            {
                if (interactedTarget.GetComponent<BlueprintObject>().isHovering == false)
                {
                    deselectMethod();
                }
            }
        }

    }

    public void Interact(InputAction.CallbackContext context)
    {
        if (playerRaycast.lastHitCollider != null)
        {
            if (interactedTarget == null)
            {
                selectedMethod();
            }
            else
            {
                deselectMethod();
                interactedTarget = playerRaycast.lastHitCollider.gameObject;
                selectedMethod();
            }
        }
    }

    public void Deselect(InputAction.CallbackContext context)
    {
        if(interactedTarget != null)
        {
            deselectMethod();
        }
    }

    public void Delete(InputAction.CallbackContext context)
    {
        if (interactedTarget != null)
        {
            GameManager.instance.setDefaultInteractText(true);
            Destroy(interactedTarget);
        }
    }

    void selectedMethod()
    {
        interactedTarget = playerRaycast.lastHitCollider.gameObject;
        Interactable target = interactedTarget.GetComponent<Interactable>();
        target.isInteractedWith = true;
        //if(target.CompareTag("Blueprint"))

    }
    public void deselectMethod()
    {
        Interactable target = interactedTarget.GetComponent<Interactable>();
        target.isInteractedWith = false;
        target.DisableOutlineObject();
        GameManager.instance.setDefaultInteractText(true);
        interactedTarget = null;
    }
}
