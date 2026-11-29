using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class tutorialarrows : MonoBehaviour
{
    [SerializeField] Text GuideText;
    [SerializeField] arrow Arrow;
    [SerializeField] textlabel label;
    GameObject ToggleParent;

    public static tutorialarrows instance { get; private set; }


    [SerializeField] bool debug=false;

    private void Awake()
    {
        instance = this;
        callbackactions = new Stack<Action>();
        ToggleParent = Arrow.transform.parent.gameObject;
        ToggleParent.SetActive(false);
    }
    [SerializeField] ArrowPointGroup debuggroup;
    private void Start()
    {
        if (debug && debuggroup)
        {
            StartPointingEvent(debuggroup);
        }
    }

    bool arrowvisible = false;
    void Update()
    {
        if (arrowvisible&&Input.GetMouseButtonDown(0))
        {
            if(Index<group.arrowpointspot.Length)
                nextspot();
            else
            {
                StopPointingEvent();
            }
        }
    }

    GameObject pointingat;
    GameObject arrowspot;
    GameObject textspot;

    ArrowPointGroup group;

    Stack<Action> callbackactions;

    int Index = 0;
    public void StartPointingEvent(ArrowPointGroup inputgroup)
    {
        if (arrowvisible)
        {
            StopPointingEvent();
        }
        print("STARTED POINTING");
        ToggleParent.SetActive(true);
        arrowvisible = true;
        Index = 0;
        group= inputgroup;
        nextspot();
    }

    public void StopPointingEvent()
    {
        arrowvisible = false;
        ToggleParent.SetActive(false);
        GuideText.text = "";
        SendCallback();
    }

    void SendCallback()
    {
        while (callbackactions.Count > 0)
        {
            callbackactions.Pop()();
        }
    }

    public void AddCallback(Action action)
    {
        callbackactions.Push(action);
    }


    void nextspot()
    {
        arrowspot = group.arrowspot[Index];
        pointingat= group.arrowpointspot[Index];
        textspot = group.textlabelspot[Index];
        GuideText.text = group.assosiatedtext[Index];
        Arrow.transform.position = arrowspot.transform.position;
        Vector3 pointvector = (pointingat.transform.position - Arrow.transform.position).normalized;
        Arrow.transform.rotation = Quaternion.Euler(0,0,Mathf.Rad2Deg * Mathf.Atan2(pointvector.y,pointvector.x));
        label.transform.position = textspot.transform.position;
        
        Index++;

    }
}
