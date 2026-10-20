using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Ball : MonoBehaviour
{
    public float bounceBoost = 1.03f;  // +3% prêdkoœci z ka¿dym odbiciem
    public float maxSpeed = 15f;       // zabezpieczenie przed przelatywaniem przez œciany

    Rigidbody rb;
    bool popped;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Launch(Vector3 direction, float speed)
    {
        rb.linearVelocity = direction.normalized * speed;   // Unity 2022 i starsze: rb.velocity
    }

    void OnCollisionEnter(Collision collision)
    {
        Vector3 v = rb.linearVelocity * bounceBoost;        // Unity 2022 i starsze: rb.velocity
        if (v.magnitude > maxSpeed)
            v = v.normalized * maxSpeed;
        rb.linearVelocity = v;
    }

    public void Pop()
    {
        if (popped) return;    // chroni przed podwójnym zliczeniem
        popped = true;
        GameManager.Instance.OnBallPopped();
        Destroy(gameObject);
    }
}