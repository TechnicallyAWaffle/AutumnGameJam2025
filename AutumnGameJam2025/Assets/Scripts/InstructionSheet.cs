using UnityEngine;

public class InstructionSheet : MonoBehaviour
{

    private Vector2 defaultPosition;
    public GameObject instructionSheetsprite;
    public GameObject openInstructionSheet;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        defaultPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void OnMouseEnter()
    {
        instructionSheetsprite.transform.position -= new Vector3(0, -10f, 0);
        openInstructionSheet.SetActive(true);
    }

    public void OnMouseExit()
    {
        instructionSheetsprite.transform.position = defaultPosition;
        openInstructionSheet.SetActive(false);
    }

}
