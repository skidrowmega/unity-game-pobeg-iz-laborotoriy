using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Dialog Stream", menuName = "Dialog/Dialog Stream")]
public class FrogDialogStreamSO : ScriptableObject
{
    
    

    [SerializeField] DialogPair[] DialogPairs;

    public string GetDialogStreamById(string id)
    {
        for (int i = 0; i < DialogPairs.Length; i++)
        {
            if (DialogPairs[i]._id == id)
            {
                return DialogPairs[i].content;
            }
        }
        return null;
    }
}
[Serializable]
public class DialogPair
{
    [SerializeField] public string _id;
    [SerializeField] [TextArea(1, 10)] public string content;
}
