using UnityEngine;



public class InstantiatePrefabOnTrigger : TriggerAction
{

    [SerializeField] GameObject Prefab;
    protected override void OnTriggerAction()
    {
        Instantiate(Prefab, transform.position, Quaternion.identity);
    }
}
