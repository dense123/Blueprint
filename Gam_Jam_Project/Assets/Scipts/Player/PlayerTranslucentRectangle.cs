using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerTranslucentRectangle : MonoBehaviour
{
    [SerializeField] GameObject TranslucentRectangle;
    bool haveTranslucentRectangle;
    Vector3 originalScaleRectangle_UnderPlayer = new Vector3(5f,5f,1f);
    [SerializeField] Material TranslucentMaterial;
    [SerializeField] PlayerFPS playerFPS;
    bool isRectangle = false;
    bool isVisible = false;
    float zDistanceOfPlayerToCreatedObject = 5f;
    float xDistanceOfPlayerToCreatedObject = 0f;
    float RectangleY = 2f;

    float minimumDistance = 4f;
    float maxDistance = 6f;

    private void Start()
    {
        if (TranslucentRectangle != null)
        {
            //originalScaleRectangle_UnderPlayer = TranslucentRectangle.transform.localScale;
            HideRectangle();
            haveTranslucentRectangle = true;
        }
        if (playerFPS == null)
            playerFPS = GetComponent<PlayerFPS>();
    }

    // Update is called once per frame
    void Update()
    {
        if(haveTranslucentRectangle)
            TranslucentRectangle.transform.localPosition = new Vector3(xDistanceOfPlayerToCreatedObject,
                RectangleY, zDistanceOfPlayerToCreatedObject);

        if (playerFPS.inBluePrintMode == true)
            DisplayRectangle();
    }



    public void SpawnTranslucentRectangle(InputAction.CallbackContext context)
    {
        if(isRectangle)
            DisplayRectangle();
        else
            HideRectangle();
        
    }

    private void DisplayRectangle()
    {
        //isVisible = !isVisible;
        Color transparent = TranslucentMaterial.color;
        transparent.a = 0.5f;
        //TranslucentMaterial.color = transparent;
        TranslucentRectangle.transform.localScale = originalScaleRectangle_UnderPlayer;
        isRectangle = false; 
    }

    public void HideRectangle()
    {
        //if (// if not parent
        //    ) {
            TranslucentRectangle.transform.localScale = Vector3.zero;
            //TranslucentMaterial.color = transparent;
            isRectangle = true;
        //} 
    }

    public void ScrollTranslucentRectangle(InputAction.CallbackContext context)
    {
        zDistanceOfPlayerToCreatedObject += context.ReadValue<Vector2>().y * Time.deltaTime;
        zDistanceOfPlayerToCreatedObject = Mathf.Clamp(zDistanceOfPlayerToCreatedObject, minimumDistance, maxDistance);
    }
}
