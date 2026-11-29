using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class DialogueBox : MonoBehaviour
{
    int Index;

    [SerializeField] bool debug=false;


    public static DialogueBox instance { get; private set;  }
    public string[] lines;

    [Header("Скорость появления символов")]
    public float textspeed;
    [Header("Звук при печати символа")]
    public AudioClip sound;
    AudioSource audioSource;

    public Text text;

    public Stack<Action> callbackactions;
    public FrogBehavior FrogBehavior;

    private void Awake()
    {
        
        audioSource = GetComponent<AudioSource>();
        if (instance)
            Debug.LogError("Упс");
        instance = this;
        callbackactions = new Stack<Action>();
    }

    private void Start()
    {
        if (debug)
        {
            string[] newlines = new string[]
            {
                "ПРивет я лягешкуа",
                "Я шас покажу тебе как выживаться"
            };
            StartDialogue(newlines);
        }
    }

    void FrogStartTalking()
    {
        if(FrogBehavior)
        {
            FrogBehavior.StartTalking();
        }
    }

    void FrogStopTalking()
    {
        if (FrogBehavior)
        {
            FrogBehavior.StopTalking();
        }
    }


    static bool InDialogue=false;
    void Update()
    {
        if (Input.GetMouseButtonDown(0)&&InDialogue)
        {
            if (text.text == lines[Index])
            {
                NextLine();
            }
            else
            {
                FrogStopTalking();
                if(routine!=null)StopCoroutine(routine);
                text.text= lines[Index];
            }
        }
    }

    Coroutine routine;

    public void StartDialogue()
    {
        FrogStartTalking();
        InDialogue = true;
        Index = 0;
        text.text = string.Empty;
        text.transform.parent.gameObject.SetActive(true);
        routine=StartCoroutine(TypeLine());
    }

    public static void StartDialogue(string[] Lines)
    {
        instance.lines = Lines;
        instance.StartDialogue();
    }
    public static void StartDialogue(string[] Lines, Action attachedaction)
    {
        AddCallback(attachedaction);
        StartDialogue(Lines);
    }

    public static void AddCallback(Action action)
    {
        instance.callbackactions.Push(action);
    }
    protected virtual void SendCallback()
    {
        while (callbackactions.Count > 0)
        {
            callbackactions.Pop()();
        }
    }

    IEnumerator TypeLine()
    {
        foreach (char line in lines[Index].ToCharArray())
        {
            text.text += line;
            audioSource.PlayOneShot(sound);
            yield return new WaitForSecondsRealtime(textspeed);
            audioSource.Stop();
        }
        FrogStopTalking();
    }

    void NextLine()
    {
        if(Index < lines.Length - 1)
        {
            FrogStartTalking();
            Index++;
            text.text = string.Empty;
            routine=StartCoroutine(TypeLine());
        }
        else
        {
            text.transform.parent.gameObject.SetActive(false);
            OnDialogEnd();
        }
    }

    private void OnDialogEnd()
    {
        if (routine != null) StopCoroutine(routine);
        InDialogue = false;
        FrogStopTalking();
        SendCallback();
        
    }
}
