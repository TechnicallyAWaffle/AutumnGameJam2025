using System.Collections.Generic;
using System.Data.SqlTypes;
using TMPro;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;

public class ReferenceManager : MonoBehaviour
{
    public Camera mainCamera;

    //Stored Refs
    public Animator patientAnimator;
    public GameObject patientObject;
    public GameObject patientViewElements;
    public GameObject surgeryViewElements;
    public GameObject mutationsObject;
    public MutationManager mutationManager;

    //Operations
    public FirstOpBacteriaFind firstOp;

    public GameManager gameManager;

    public static ReferenceManager Instance;

    public static ReferenceManager GetInstance() { return Instance; }
    void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        
    }

}