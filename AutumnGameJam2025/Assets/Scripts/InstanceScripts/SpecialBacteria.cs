using UnityEngine;

public class SpecialBacteria : MonoBehaviour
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
        Vector3 viewportPoint = Camera.main.WorldToViewportPoint(transform.position);
        bool isVisible = viewportPoint.x >= 0.25 && viewportPoint.x <= 0.75 &&
                         viewportPoint.y >= 0.25 && viewportPoint.y <= 0.75 &&
                         viewportPoint.z > 0; // z > 0 ensures it's not behind the camera
        Debug.Log(isVisible);

        if (isVisible)
        {
            delayBetweenMoves = 0.2f;
            swimPower = 1.5f;
        }
        else
        {
            delayBetweenMoves = 0.5f;
            swimPower = 1f;
        }


        currentTime -= Time.deltaTime;

        if (currentTime <= 0.0f)
        {
            currentTime = delayBetweenMoves;
            rb.AddForce(transform.up * swimPower, ForceMode2D.Impulse);
        }
    }

}
