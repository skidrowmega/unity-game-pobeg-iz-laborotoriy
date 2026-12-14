using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] Vector2 offset = new Vector2(0,-12);
    [SerializeField] float Speed = 10;


    static List<CameraFollow> CameraFollows;

    void Start()
    {
        if(CameraFollows==null) CameraFollows = new List<CameraFollow>();
        CameraFollows.Add(this);
        player = Player.player;
        Vector3 newposition = player.transform.position;
        newposition.y = transform.position.y;
        transform.position = newposition;
    }

    // Update is called once per frame
    void Update()
    {
        follow();
    }

    void follow()
    {
        Vector3 newpos = new Vector3(player.transform.position.x + offset.x, transform.position.y, player.transform.position.z + offset.y);
        transform.position = Vector3.MoveTowards(transform.position,newpos,Speed*Time.deltaTime*Mathf.Clamp(Vector3.Distance(transform.position, newpos), 0.5f, 5));
    }

    void instantpan()
    {
        Vector3 newpos = new Vector3(player.transform.position.x + offset.x, transform.position.y, player.transform.position.z + offset.y);
        transform.position = newpos;
    }

    public static void PanCamera()
    {

        CameraFollows.ForEach( cam=>cam.instantpan());
    }

}
