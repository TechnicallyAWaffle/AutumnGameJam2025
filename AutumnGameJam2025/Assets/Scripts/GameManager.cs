using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    ReferenceManager referenceManager;

    public delegate void ScrollEventDelegate(float mouseZoomInput);
    public event ScrollEventDelegate OnCameraZoomChange;

    //Runtime Vars
    public float zoomSpeed;
    public float defaultCameraSize;
    public float zoomedInCameraSize;

    public float dragSpeed = -1;
    private Vector3 lastMousePosition;


    public float minFov;
    public float maxFov;
    public float zoomSensitivity;

    public bool isInSurgeryView = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        referenceManager = ReferenceManager.Instance;
    }
        // Update is called once per frame
    void Update()
    {
        //Debug.Log(Input.GetAxis("Mouse ScrollWheel") * zoomSensitivity);
        float mouseZoomInput = Input.GetAxis("Mouse ScrollWheel") * zoomSensitivity;
        if (mouseZoomInput != 0 && isInSurgeryView)
        {
            float fov = Camera.main.orthographicSize;
            fov -= mouseZoomInput;
            fov = Mathf.Clamp(fov, minFov, maxFov);
            Camera.main.orthographicSize = fov;
            //OnCameraZoomChange(mouseZoomInput);
        }


        if (Input.GetMouseButton(1) && isInSurgeryView)
        {
            Vector3 currentMousePosition = Input.mousePosition;
            Vector3 deltaMousePosition = Camera.main.ScreenToWorldPoint(currentMousePosition) - Camera.main.ScreenToWorldPoint(lastMousePosition);
            Camera.main.transform.position -= deltaMousePosition * dragSpeed;
            lastMousePosition = currentMousePosition;
        }
        else
        {
            lastMousePosition = Input.mousePosition;
        }
    }

    public void EnterSurgeryView()
    {
        StartCoroutine(EnterOrExitSurgeryView(false, zoomedInCameraSize));
    }

    public void ExitSurgeryView()
    {
        StartCoroutine(EnterOrExitSurgeryView(true, defaultCameraSize));
    }

    private IEnumerator EnterOrExitSurgeryView(bool isExit, float cameraSize)
    {
        if (isExit)
            referenceManager.patientAnimator.SetTrigger("ExitSurgeryView");
        else
            referenceManager.patientAnimator.SetTrigger("EnterSurgeryView");

        float timer = 0f;

        while (timer < 1f)
        {
            timer += Time.deltaTime * zoomSpeed;

            if (isExit)
                referenceManager.mainCamera.orthographicSize = Mathf.Lerp(cameraSize, defaultCameraSize, timer);
            else
                referenceManager.mainCamera.orthographicSize = Mathf.Lerp(defaultCameraSize, cameraSize, timer);
            yield return null; // Wait for the next frame

        }
        if (isExit)
        {
            referenceManager.patientViewElements.SetActive(true);
            referenceManager.surgeryViewElements.SetActive(false);
            isInSurgeryView = false;
        }
        else
        {
            referenceManager.patientViewElements.SetActive(false);
            referenceManager.surgeryViewElements.SetActive(true);
            isInSurgeryView = true;
        }
            referenceManager.mainCamera.fieldOfView = defaultCameraSize;
    }

}
