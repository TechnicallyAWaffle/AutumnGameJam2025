using UnityEngine;
using UnityEngine.InputSystem;

public class WorldTool : MonoBehaviour
{
    private bool isHeld = false;
    private Vector3 originalPosition;
    public ReferenceManager referenceManager;

    private void Start()
    {
        originalPosition = transform.position;
        referenceManager = ReferenceManager.Instance;
    }

    
    private void Update()
    {

        if (isHeld)
            transform.position = 
                new Vector3(Camera.main.ScreenToWorldPoint(Input.mousePosition).x, 
                Camera.main.ScreenToWorldPoint(Input.mousePosition).y, transform.position.z);

        if (Input.GetMouseButtonDown(0))
        {   
            if (DoRayCast().collider.gameObject == this)
            { 
                isHeld = true;
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            isHeld = false;
            transform.position = originalPosition;
            if (DoRayCast().collider.gameObject == referenceManager.patientObject)
            {
                DoFunction();
            }
        }
    }

    protected virtual void DoFunction()
    { 
        
    }

    protected RaycastHit2D DoRayCast()
    {
        Vector3 mousePosition = Input.mousePosition;
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(worldPosition, Vector2.zero);
        return hit;
    }


}
