using System;
using UnityEngine;
using UnityEngineInternal;

public class ball_script : MonoBehaviour
{
    public int points;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log (points);
    }
    private void OnColliderenter(Collider2D other)
    {
        Debug.Log("Collision met: " + other.name);

        if (other.CompareTag("peggle"))
        {
            points += 100;
        }
    }
}
