using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Tracing;
using UnityEditor.ShaderGraph.Serialization;
using UnityEngine;
using UnityEngine.Rendering;


public class PECHKAANIMATION : TriggerAction
{

    Animator animator;

    int tutorialstage = 0;

    [SerializeField] FrogDialog dialog;


    [SerializeField] FrogBehavior frogbehavior;

    [SerializeField] GameObject OvenCamera; //Камера которая направлена на печку



    private void Awake()
    {

        animator = GetComponentInChildren<Animator>();
    }
    protected override void Start()
    {
        base.Start();
        for (int i = 0; i < playerui.Length; i++)
        {
            playerui[i].SetActive(false);
        }
        if (!DialogueBox.instance.FrogBehavior)
        {
            DialogueBox.instance.FrogBehavior = frogbehavior;
        }
    }

    protected override void OnTriggerAction()
    {
        Player.player.IsStunned = true;
        OvenCamera.SetActive(true);
        animator.Play("Opening");
        Invoke(nameof(startfrogdialogue), 2.08f);
    }

    [SerializeField] ArrowPointGroup InventoryArrows;
    [SerializeField] ArrowPointGroup CuttingArrows;
    [SerializeField] ItemScriptableObject VESLOLOG;
    void startfrogdialogue()
    {

        switch (tutorialstage)
        {
            case 0:
                {
                    print("Начинаю приветствие лягушки");
                    Player.player.IsStunned = true;
                    OvenCamera.SetActive(true);
                    dialog.InitiateDialog(ParseLines(frogdialog.GetDialogStreamById("hello")), OnDialogueEnd);
                    break;
                }
            case 1:
                {
                    print("Начинаю обучение вырезанию");
                    Player.player.IsStunned = true;
                    OvenCamera.SetActive(true);

                    inventoryui.SetActive(true);
                    if (!InventoryManager.instance.didAwake) InventoryManager.instance.Awake();
                    if (!InventoryManager.instance.didStart) InventoryManager.instance.Start();

                    dialog.InitiateDialog(ParseLines(frogdialog.GetDialogStreamById("cutting")), OnDialogueEnd);
                    break;
                }
            case 2:
                {
                    dialog.AddCallback(() => { InventoryManager.instance.ForceSetShowInventory(true); });
                    dialog.InitiateDialog(ParseLines(frogdialog.GetDialogStreamById("cuttingexplaining")));
                    dialog.AddCallback(() => { tutorialarrows.instance.StartPointingEvent(InventoryArrows); });
                    tutorialarrows.instance.AddCallback(() => { InventoryManager.instance.AllowUse = true; });
                    InventoryManager.instance.AllowUse = false;
                    InventoryManager.instance.AddItem(VESLOLOG);// СЮДА БРЕВНО СУВАТЬ

                    CutoutManager.instance.cuttingboard.Timer = 1000000;
                    StartCoroutine(EventListener(
                        () =>
                        {
                            return CutoutManager.IsCuttingOut;
                        },
                        () =>
                        {
                            tutorialstage++;
                            startfrogdialogue();
                        }
                        ));

                    break;
                }
            case 3:
                {

                    tutorialarrows.instance.StartPointingEvent(CuttingArrows);
                    CutoutManager.instance.cuttingboard.cuttingallowed = false;
                    tutorialarrows.instance.AddCallback
                        (
                        () =>
                        {
                            CutoutManager.instance.cuttingboard.cuttingallowed = true;
                        }
                        );
                    StartCoroutine(EventListener(
                        () =>
                        {
                            return !CutoutManager.IsCuttingOut;
                        },
                        () =>
                        {
                            tutorialstage++;
                            startfrogdialogue();
                        }
                        ));
                    break;
                }
            case 4:
                {
                    if (CutoutManager.instance.finalScore < 0.5f)
                    {
                        tutorialstage=2;
                        dialog.InitiateDialog(ParseLines(frogdialog.GetDialogStreamById("cuttingfail")));
                        dialog.AddCallback( () =>{ Invoke(nameof(startfrogdialogue),0f); });
                        break;
                    }
                     

                    dialog.InitiateDialog(ParseLines(frogdialog.GetDialogStreamById("cuttingended")));
                    dialog.AddCallback( () => {
                        OnDialogueEnd();
                        OvenCamera.SetActive(false);
                        GetComponent<Collider>().enabled = false;
                    });

                    break;
                }
            case 5:
                {
                    break;
                }
            default:
                {
                    break;
                }
        }
    }

    IEnumerator EventListener(Func<bool> action,Action callback)
    {
        while (!action())
        {
            yield return new WaitForEndOfFrame();
        }
        callback();
    }

    [Header("Сюда Пихать всё то что не должно присутствовать в начале обучения")]
    [SerializeField]
    GameObject[] playerui;

    [Header("Сюда пихать элементы ui")]
    [SerializeField] GameObject inventoryui;

    [Header("Здесь весь текст что говорит жаба")]

    [SerializeField] FrogDialogStreamSO frogdialog;
    
    void OnDialogueEnd()
    {
        Player.player.IsStunned = false;
        print("DIALOGUEENDED");
        tutorialstage++;
        Invoke(nameof(startfrogdialogue),0f);
    }
    string[] ParseLines(string lines)
    {
        string[] parsedlines= lines.Split(new char[] { '\n' });
        //foreach (string line in parsedlines)
        //{
        //    print(line);
        //}
        return parsedlines;
    }

}
