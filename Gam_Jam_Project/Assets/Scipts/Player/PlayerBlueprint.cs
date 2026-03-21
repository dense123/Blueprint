using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBlueprint : MonoBehaviour
{
    //[SerializeField] GameObject Sphere;
    //[SerializeField] GameObject Cube;
    Vector3 originalBlueprintMode_LocalPosition = new Vector3(0.57f,1.15f,1.124f);
    Quaternion originalBlueprintMode_LocalRotation = Quaternion.Euler(0,180,0);
    Vector3 originalBlueprintMode_LocalScale = new Vector3(0.6f,0.6f,0.1f);

    public Vector3 OriginalBlueprintMode_LocalPosition
    {
        get { return originalBlueprintMode_LocalPosition; }
        private set { originalBlueprintMode_LocalPosition = value; }
    }

    public Quaternion OriginalBlueprintMode_LocalRotation 
    { get => originalBlueprintMode_LocalRotation; private set => originalBlueprintMode_LocalRotation = value; }
    public Vector3 OriginalBlueprintMode_LocalScale 
    { get => originalBlueprintMode_LocalScale; private set => originalBlueprintMode_LocalScale = value; }
    
    Vector3 holsteredBlueprint_LocalPosition= new Vector3(0.6f,0.3f,0.3f);
    Quaternion holsteredBlueprint_LocalRotation= Quaternion.Euler(0f, 270f, 270f);
    Vector3 holsteredBlueprint_LocalScale = new Vector3(0.5f, 0.5f, 0.1f);
    public Vector3 HolsteredBlueprint_LocalPosition 
    { get => holsteredBlueprint_LocalPosition; private set => holsteredBlueprint_LocalPosition = value; }
    public Quaternion HolsteredBlueprint_LocalRotation 
    { get => holsteredBlueprint_LocalRotation; private set => holsteredBlueprint_LocalRotation = value; }
    public Vector3 HolsteredBlueprint_LocalScale 
    { get => holsteredBlueprint_LocalScale; private set => holsteredBlueprint_LocalScale = value; }


    [HideInInspector]
    public Transform Blueprint;
    bool isBlueprintOpen;

    [HideInInspector]
    public GameObject Rectangle;
    bool RectangleChangeParent;

    // Start is called before the first frame update
    void Start()
    {

        if (Blueprint != null)
        {
            GetComponent<PlayerFPS>().Blueprint = Blueprint;
        // play animation
            Blueprint.localPosition = holsteredBlueprint_LocalPosition;
            Blueprint.localRotation = holsteredBlueprint_LocalRotation;
            Blueprint.localScale = holsteredBlueprint_LocalScale;
            // spawn at "holster"
        }
        else
            Debug.LogWarning("Blueprint null!");

    }

    // Update is called once per frame
    void Update()
    {
        if (!isBlueprintOpen) 
        {
            Blueprint.localPosition = holsteredBlueprint_LocalPosition;
        }
    }

    public void OpenBlueprint()
    {
        //Blueprint.GetComponent<Animator>().SetBool("IsOpen", true);
        Blueprint.localPosition = originalBlueprintMode_LocalPosition;
        Blueprint.localRotation = originalBlueprintMode_LocalRotation;
        Blueprint.localScale = originalBlueprintMode_LocalScale;
        isBlueprintOpen = true;
    }

    public void CloseBlueprint()
    {
        //Blueprint.GetComponent<Animator>().SetBool("IsOpen", false);
        Blueprint.localPosition = holsteredBlueprint_LocalPosition;
        Blueprint.localRotation = holsteredBlueprint_LocalRotation;
        Blueprint.localScale = holsteredBlueprint_LocalScale;
        isBlueprintOpen = false;
    }


}
