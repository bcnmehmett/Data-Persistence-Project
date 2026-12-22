using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    private Rigidbody m_Rigidbody;

    void Start()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
    }
    
    private void OnCollisionExit(Collision other)
    {
        var velocity = m_Rigidbody.linearVelocity;
        
        //after a collision we accelerate a bit
        velocity += velocity.normalized * 0.02f; // zorluk seviyesi
        
        //check if we are not going totally vertically as this would lead to being stuck, we add a little vertical force
        if (Vector3.Dot(velocity.normalized, Vector3.up) < 0.1f)
        {
            velocity += velocity.y > 0 ? Vector3.up * 0.5f : Vector3.down * 0.5f;
        }

        // Seçilen zorluğa göre maksimum hız tavanı (başlangıç hızının +1.5 fazlası)
        float maxSpeed = StartManager.Instance != null ? StartManager.Instance.difficultySpeed + 1.5f : 5.0f;

        //max velocity
        if (velocity.magnitude > maxSpeed)
        {
            velocity = velocity.normalized * maxSpeed;
        }

        m_Rigidbody.linearVelocity = velocity;
    }
}
