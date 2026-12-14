using System;
using UnityEngine;

public class openbloknot : MonoBehaviour
{

    [SerializeField] GameObject toggleenabled;

    [SerializeField] float toggleDistance;

    [SerializeField] Trigger callbackfunctiontocall;
    private bool isActive = false;


    private void Start()
    {
        if(callbackfunctiontocall)callbackfunctiontocall.AddCallback(DestroyLoaded);
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.E) && Vector3.Distance(Player.player.transform.position, transform.position) <= toggleDistance)
        {
            isActive = !isActive;
            toggleenabled.SetActive(isActive);
            if (isActive)
            {
                Time.timeScale = 0f;
            }
            else
            {
                Time.timeScale = 1f;
            }
        }
    }
    public void DestroyLoaded()
    {
        Destroy(toggleenabled);
        Destroy(gameObject);
    }






}
