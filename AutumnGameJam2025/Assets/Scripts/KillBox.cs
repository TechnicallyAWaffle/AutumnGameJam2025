using UnityEngine;

public class KillBox : MonoBehaviour
{
    ReferenceManager referenceManager;

    private void Start()
    {
        referenceManager = ReferenceManager.Instance;

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bacteria"))
        {
            Destroy(collision.gameObject);
            referenceManager.firstOp.ReplaceBacteria(collision.gameObject);
        }
        if(collision.gameObject.CompareTag("OtherBacteria"))
            Destroy(collision.gameObject);
        if (collision.gameObject.CompareTag("SpecialBacteria"))
            collision.transform.GetComponent<Rigidbody2D>().rotation += Random.Range(100f, 180f);
    }
}
