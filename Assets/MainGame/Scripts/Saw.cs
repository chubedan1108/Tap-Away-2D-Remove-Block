using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Saw : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other) //collision can dung gidibody
    {
        Block block = other.GetComponent<Block>();
        if (block != null)
        {
            Debug.Log("va cham trigger");
            Destroy(block.gameObject);
        }
    }
}
