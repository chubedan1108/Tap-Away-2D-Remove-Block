using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SawVisual : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 300f;
    private void Update()   
    {
        transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
    }
}
