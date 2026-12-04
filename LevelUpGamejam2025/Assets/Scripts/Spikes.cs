using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spikes : MonoBehaviour
{
    [SerializeField] DeathHandler deathHandler;

    void Awake()
    {
        GameObject Player = GameObject.FindWithTag("Player");
        deathHandler = Player.GetComponent<DeathHandler>();
    }

    void OnCollisionEnter2D(Collision2D other)
    {
         Debug.Log("Collision with: " + other);
        if (other.transform.tag == "Player")
        {
            deathHandler.OnDeath();
        }
    }
}
