using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Carmover : MonoBehaviour
{
    [SerializeField] private float carSpeed = 6f;
    private CharacterController playerScript;

    void Start()
    {
        playerScript = FindObjectOfType<CharacterController>();
    }

    void Update()
    {
        if (playerScript != null && playerScript.isAlive)
        {
            transform.Translate(0f, 0f, carSpeed * Time.deltaTime);
        }
    }
}