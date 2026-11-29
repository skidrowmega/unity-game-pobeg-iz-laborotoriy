using UnityEngine;

public class GravPushVisual : MonoBehaviour
{
    void Start()
    {
        Rigidbody[] pieces = GetComponentsInChildren<Rigidbody>();
        foreach (Rigidbody rb in pieces)
        {
            Vector3 force = transform.forward * 25f + Vector3.up * 5f;
            rb.AddForce(force, ForceMode.Impulse);
            rb.AddTorque(transform.right * 12f, ForceMode.Impulse);
        }
        Destroy(gameObject, 2.5f);
    }
}
