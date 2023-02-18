using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scaling : MonoBehaviour
{
    public float ChangeSpeed = 0.1f;
    private Vector3 maximum = new Vector3(5f,5f,5f);
    private Vector3 minmum = new Vector3(1f,1f,1f);
    public GameObject map;

    private bool isMouseDown = false;
    private Vector3 lastMousePosition = Vector3.zero;
    void Update()
    {
        return;
        /*
        if (Input.GetAxis("Mouse ScrollWheel") != 0)
        {
            //print(map.transform.localScale);
            if (map.transform.localScale.magnitude <= maximum.magnitude && map.transform.localScale.magnitude >= minmum.magnitude)
            {
                Vector3 delta = new Vector3(Input.GetAxis("Mouse ScrollWheel") * ChangeSpeed, Input.GetAxis("Mouse ScrollWheel") * ChangeSpeed,Input.GetAxis("Mouse ScrollWheel") * ChangeSpeed);
                map.transform.localScale += delta;
            }
            if(map.transform.localScale.magnitude> maximum.magnitude) map.transform.localScale = maximum;
            if (map.transform.localScale.magnitude < minmum.magnitude) map.transform.localScale = minmum;
            //print(Input.GetAxis("Mouse ScrollWheel") * ChangeSpeed);
        }

        if (Input.GetMouseButtonDown(0))
        {
            isMouseDown = true;
        }
        if (Input.GetMouseButtonUp(0))
        {
            isMouseDown = false;
            lastMousePosition = Vector3.zero;
        }
        if (isMouseDown&& Input.GetMouseButtonDown(0))
        {
            if (isMouseDown)
            {
                // print("drag");
                if (lastMousePosition != Vector3.zero)
                {
                    Vector3 offset = Camera.main.ScreenToWorldPoint(Input.mousePosition) - lastMousePosition;
                    Vector3 delta = new Vector3(offset.x / 2, offset.y / 2, offset.z / 2);
                    print(delta);
                    map.transform.position += delta;
                }
                lastMousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            }
        }
        */
    }
}
