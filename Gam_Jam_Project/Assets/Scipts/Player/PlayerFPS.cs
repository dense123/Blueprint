using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;// Unity's InputSystem. 

public class PlayerFPS : MonoBehaviour
{
    // Brackeys tutorial https://www.youtube.com/watch?v=_QajrabyTJc

    [SerializeField] Transform camera;
    Vector3 cameraFPSOffset;
    Vector3 cameraVector3rd = new Vector3(0f, 5f, -5f);
    Vector3 cameraVector1st = new Vector3(0f, 1.258f, 0.149f);
    private bool inThirdPersonMode = false;
    private bool inFirstPersonMode = false;
    public bool inBluePrintMode = false;
    [SerializeField] Transform TranslucentRectangle;
    [HideInInspector] public Transform Blueprint;
    bool hasBlueprint;
    [SerializeField] Menu menu;

    private bool triggerThirdPersonMode = true;
    private bool triggerFirstPersonMode = true;
    private bool triggerBlueprintMode = false;

    Vector2 lookInput;
    public float mouseSensitivity = 100f;
    float xRotation = 0f;

    private PlayerMovement playerMovement;
    private PlayerTranslucentRectangle playerTranslucentRectangle;
    private PlayerRaycast playerRaycast;
    
    [SerializeField] private float lerpSpeed = 10f;
    private bool isCameraLerping;

    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // Lock cursor inside game
        if (camera == null)
        {
            camera = GetComponentInChildren<Camera>().transform;
        }
        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();
        
        if (playerRaycast == null)
            playerRaycast = GetComponent<PlayerRaycast>();
        if(playerTranslucentRectangle == null)
            playerTranslucentRectangle = GetComponent<PlayerTranslucentRectangle>();

        if (menu == null)
            menu = GameManager.instance.Menu;
    }

    // Update is called once per frame
    void Update()
    {
        if (Blueprint != null)
        {
            hasBlueprint = true;
        }
        if (isCameraLerping)
        {
            Quaternion OriginalRot = camera.rotation;
            camera.LookAt(TranslucentRectangle.position);
            Quaternion NewRot = camera.rotation;
            camera.rotation = OriginalRot;
            camera.rotation = Quaternion.Lerp(camera.rotation, NewRot, lerpSpeed * Time.deltaTime);
            xRotation = camera.rotation.x; // Prevents snapping back to original rotation b4 lerp
        }

        //if(triggerThirdPersonMode == true)
        //{
        //    Camera.LookAt(transform);
        //}
    }

    public void Look(InputAction.CallbackContext context)
    {
        if (inBluePrintMode == false)
        {
            lookInput = context.ReadValue<Vector2>() * mouseSensitivity * Time.deltaTime;
            xRotation -= lookInput.y;
            if (menu.isPaused)
            {
                Cursor.lockState = CursorLockMode.None;
            }
            else
                Cursor.lockState = CursorLockMode.Locked;

            xRotation = Mathf.Clamp(xRotation, -80f, 80f);

            camera.localRotation = Quaternion.Euler(xRotation, 0f, 0f); // up and down camera

            transform.Rotate(Vector3.up * lookInput.x); // Side to side camera movement

        }
    }

    public void SwitchViewMode(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            // When TAB is pressed

            //if (triggerThirdPersonMode)
            //{
            //    ActivateThirdPersonMode();
            //}
            if (inFirstPersonMode == false)
            {
                ActivateFirstPersonMode();
            }
            else if (inBluePrintMode == false && hasBlueprint)
            {
                ActivateBlueprintMode();
            }
        }
    }

    //void ActivateThirdPersonMode()
    //{
    //    if (inThirdPersonMode == false) // Prevent code from running again
    //    {
    //        isCameraLerping = false;
    //        Blueprint.SetActive(false);
    //        camera.SetParent(transform);

    //        camera.localPosition = cameraVector3rd;
    //        playerMovement.CanMove = true;

    //        inThirdPersonMode = true;
    //    }
    //    else
    //    {
    //        inThirdPersonMode = false;
    //        triggerThirdPersonMode = false;
    //        triggerFirstPersonMode = true;
    //    }
    //}

    void ActivateFirstPersonMode()
    {
        if (inFirstPersonMode == false) // Prevent code from running again
        {
            if (Blueprint != null)
            {
                //Blueprint.SetActive(false);

                Blueprint.GetComponent<BlueprintLinkToRectangle>().isEditing = false;

                // wait one frame before hiding rectangle
                StartCoroutine(DelayedHideRectangle());

                GetComponent<PlayerBlueprint>().CloseBlueprint();
            }
            else
                Debug.LogError("No Blueprint found!! Under ActivateFirstPersonMode PlayerFPS.Script ");

            isCameraLerping = false;
            camera.SetParent(transform);
            //camera.localPosition = cameraVector1st; 


            playerMovement.CanMove = true;
            playerRaycast.isAbleToInteract = true;

            inBluePrintMode = false;
            inFirstPersonMode = true;
        }
    }

    
    public void ActivateBlueprintMode()
    {
        if (playerMovement.isGrounded == true)
        {
            if (Blueprint != null)
            { 
                //Blueprint.SetActive(true);
                GetComponent<PlayerBlueprint>().OpenBlueprint();

                Cursor.lockState = CursorLockMode.Confined;
                isCameraLerping = true;
                playerMovement.CanMove = false;
                playerRaycast.isAbleToInteract = false;

                inFirstPersonMode = false;
                inBluePrintMode = true;
            }
            else
                Debug.LogError("No Blueprint found!! Under ActivateBlueprintMode Under PlayerFPS.Script");
        }

    }
    IEnumerator DelayedHideRectangle()
    {
        yield return null; // wait 1 frame

        playerTranslucentRectangle.HideRectangle();
    }
}
