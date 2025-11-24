using UnityEditor.SceneManagement;
using UnityEngine;

public class Mutation : MonoBehaviour
{
    ReferenceManager referenceManager;
    public float cameraFOVNeededToBeOpaque;
    private SpriteRenderer spriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        referenceManager = ReferenceManager.Instance;
        spriteRenderer = GetComponent<SpriteRenderer>();
        referenceManager.gameManager.OnCameraZoomChange += AdjustAlphaValueBasedOnMouseScroll;
    }

    private void OnEnable()
    {
        if(referenceManager)
            referenceManager.gameManager.OnCameraZoomChange += AdjustAlphaValueBasedOnMouseScroll;
    }

    private void OnDisable()
    {
        referenceManager.gameManager.OnCameraZoomChange -= AdjustAlphaValueBasedOnMouseScroll;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void AdjustAlphaValueBasedOnMouseScroll(float value)
    {
        float howFarFromTheTargetFOVAreWe = Mathf.Abs(cameraFOVNeededToBeOpaque - Camera.main.orthographicSize);
        float newAlphaValue = 1 - (howFarFromTheTargetFOVAreWe / referenceManager.gameManager.defaultCameraSize);
        Debug.Log(newAlphaValue);
        Color tmp = spriteRenderer.color;
        tmp.a = newAlphaValue;
        spriteRenderer.color = tmp;
    }

}
