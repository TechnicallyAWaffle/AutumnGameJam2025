using NUnit.Framework;
using UnityEngine;

public class Operation : MonoBehaviour
{

    public GameObject[] mutationsAffected;
    public bool isActiveOperation = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }   

    public virtual void OperationSuccess()
    {
        OperationEnd();
        foreach (GameObject mutation in mutationsAffected)
        {
            mutation.SetActive(false);
        }
    }
    public virtual void OperationFail()
    {
        OperationEnd();
        foreach (GameObject mutation in mutationsAffected)
        {
            mutation.SetActive(true);
        }
    }

    public virtual void OperationEnd()
    {
        foreach (GameObject mutation in mutationsAffected)
        {
            mutation.SetActive(true);
        }
    }


}
