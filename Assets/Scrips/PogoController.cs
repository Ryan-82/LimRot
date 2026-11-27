using UnityEngine;
using System.Collections;

[RequireComponent(typeof(BoxCollider))]
public class PogoController : MonoBehaviour
{
    [SerializeField] private float recoilForce = 10f;

    private BoxCollider boxCollider;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider>();
    }


    private void OnCollisionEnter(Collision collision)
    {
        // Check if the collision is with the player
        if (collision.gameObject.CompareTag("Player"))
        {
            // Get the player's Rigidbody component
            Rigidbody playerRigidbody = collision.gameObject.GetComponent<Rigidbody>();

            if (playerRigidbody != null)
            {
                // Calculate the direction of the recoil force
                Vector3 recoilDirection = (collision.transform.position - transform.position).normalized;

                // Apply the recoil force to the player
                playerRigidbody.AddForce(recoilDirection * recoilForce, ForceMode.Impulse);
            }
        }
    }
}
