using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UIElements;
using UnityEngine;

public class DummyCreatedObject : MonoBehaviour
{
    Vector3 GetMousePos()
    {
        return Camera.main.WorldToScreenPoint(transform.position);
    }

    Vector3 mousePos;

    public bool isMoveable = true;
    static bool IS_CREATED = true;
    public bool is_created
    {
        get { return IS_CREATED; }
        set { IS_CREATED = value; }
    }
    Rigidbody rb;
    public bool isDetachedFromRectangleParent;

    
    public Transform RectangleChild;
    //public Transform BlueprintControlChild;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        rb.velocity = Vector3.zero;
        if (IS_CREATED)
        {
            Vector3 clampedPos = transform.localPosition;

            clampedPos.x = Mathf.Clamp(transform.localPosition.x, -0.4f, 0.4f);
            clampedPos.y = Mathf.Clamp(transform.localPosition.y, -0.4f, 0.4f);
            clampedPos.z = 0f;
            transform.localPosition = clampedPos;
            RectangleChild.localPosition = transform.localPosition;

        }
        else if (RectangleChild != null)
        {
            RectangleChild.parent = null;
            RectangleChild.GetComponent<CreatedObjects>().isMovingInBlueprint = false;
            RectangleChild.localScale = Vector3.one;
            RectangleChild = null;
            isDetachedFromRectangleParent = true;
            Destroy(gameObject);
        }
    }

    private void OnMouseDown()
    {
        mousePos = Input.mousePosition - GetMousePos();

    }

    private void OnMouseDrag()
    {
        transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition - mousePos);
    }

    private void OnMouseUp()
    {

    }
}
