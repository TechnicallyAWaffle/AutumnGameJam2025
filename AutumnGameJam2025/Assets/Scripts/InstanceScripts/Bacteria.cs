using System.Threading;
using UnityEngine;

public class Bacteria : MonoBehaviour
{
    public float delayBetweenMoves;
    public float currentTime;
    public float swimPower;

    public Animator animator;
    public Rigidbody2D rb;

    private void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        currentTime -= Time.deltaTime;

        if (currentTime <= 0.0f)
        {
            currentTime = delayBetweenMoves + Random.Range(-1,1);
            //animator.SetTrigger();
            rb.AddForce(transform.up * swimPower, ForceMode2D.Impulse);
        }
    }
}
