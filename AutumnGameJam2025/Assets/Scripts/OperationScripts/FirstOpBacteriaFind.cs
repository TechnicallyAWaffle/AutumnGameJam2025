using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEditor.Tilemaps;

public class FirstOpBacteriaFind : Operation
{
    public int numberOfBacterias;
    public List<GameObject> bacterias = new List<GameObject>();
    public GameObject bacteriaPrefab;
    public GameObject specialBacteria;
    public GameObject specialBacteriaPrefab;
    public GameObject otherBacteriaPrefab;
    public GameObject yetAnotherBacteriaPrefab;
    public float raycastDistance;

    private void OnEnable()
    {
        if (isActiveOperation) return;
        isActiveOperation = true;
        for (int i = 0; i < numberOfBacterias; i++)
        {
            SpawnBacteria();
        }
        for (int i = 0; i < numberOfBacterias + 10; i++)
        {
            SpawnOtherBacteria();
        }
        for (int i = 0; i < numberOfBacterias + 10; i++)
        {
            SpawnYetAnotherBacteria();
        }
        specialBacteria = Instantiate(specialBacteriaPrefab,
                new Vector3(Random.Range(9, -9), Random.Range(8, -8), -1), Quaternion.Euler(0, 0, Random.Range(0f, 360f)));
    }


    public void SpawnBacteria()
    {
        bacterias.Add(Instantiate(bacteriaPrefab,
                new Vector3(Random.Range(9, -9), Random.Range(8, -8), -1), Quaternion.Euler(0, 0, Random.Range(0f, 360f)))); 
    }

    public void SpawnOtherBacteria()
    {
        bacterias.Add(Instantiate(otherBacteriaPrefab,
                new Vector3(Random.Range(9, -9), Random.Range(8, -8), -1), Quaternion.Euler(0, 0, Random.Range(0f, 360f))));
    }

    public void SpawnYetAnotherBacteria()
    {
        bacterias.Add(Instantiate(yetAnotherBacteriaPrefab,
                new Vector3(Random.Range(9, -9), Random.Range(8, -8), -1), Quaternion.Euler(0, 0, Random.Range(0f, 360f))));
    }

    public void ReplaceBacteria(GameObject bacteria)
    {
        bacterias.Remove(bacteria);
        SpawnBacteria();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("meow");
            Vector3 mousePosition = Input.mousePosition;
            Vector2 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(worldPosition, Vector2.zero);

            // Perform the raycast
            if (hit)
            {
                Debug.Log(hit.collider.gameObject.tag);
                if (hit.collider.gameObject.CompareTag("Bacteria") || hit.collider.gameObject.CompareTag("OtherBacteria"))
                {

                    foreach (GameObject bacteria in bacterias)
                    {
                        int goodGuys = 0;
                        int badGuys = 0;
                        if (bacteria.CompareTag("Bacteria"))
                        {
                            goodGuys++;
                        }
                        else
                        {
                            badGuys++;
                        }
                        if ((goodGuys / badGuys) <= 0.2f)
                        {
                            OperationFail();
                        }

                     }

                    Destroy(hit.collider.gameObject);
                    bacterias.Remove(hit.collider.gameObject);
                }
                if (hit.collider.gameObject.CompareTag("SpecialBacteria"))
                {
                    Destroy(hit.collider.gameObject);
                    OperationSuccess();
                }
                

            }
        }
    }

    public override void OperationSuccess()
    {
        base.OperationSuccess();
    }

    public override void OperationFail()
    {
        
        base.OperationFail();

    }

    public override void OperationEnd()
    {
        base.OperationEnd();
        foreach (GameObject bacteria in bacterias)
        {

            if (bacteria)
                Destroy(bacteria);
        }
    }

}
