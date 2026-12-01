using UnityEngine;
using TMPro;
using System;

public class cuttingScript : MonoBehaviour
{
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        // Handle jumping
        if (Input.GetButtonDown("Jump"))
        {
            rb.position = rb.position + Vector2.right * 2;
        }
    }
}
