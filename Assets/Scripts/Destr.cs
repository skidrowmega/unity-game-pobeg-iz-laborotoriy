using UnityEngine;

public class Destr : MonoBehaviour
{
    void Start()
    {
        Rigidbody[] pieces = GetComponentsInChildren<Rigidbody>();
        foreach (Rigidbody rb in pieces)
        {
            rb.AddExplosionForce(15f, transform.position, 8f, 2f, ForceMode.Impulse);
        }
        Destroy(gameObject, 2.5f);
    }
}
