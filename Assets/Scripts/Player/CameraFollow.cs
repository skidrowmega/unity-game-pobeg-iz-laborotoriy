using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Vector2 offset = new Vector2(0,-12);
    [SerializeField] float Speed = 10;



    void Start()
    {
        //if(CameraFollows==null) CameraFollows = new List<CameraFollow>();
        //CameraFollows.Add(this);
        Vector3 newposition = Player.player.transform.position;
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
        Vector3 newpos = new Vector3(Player.player.transform.position.x + offset.x, transform.position.y, Player.player.transform.position.z + offset.y);
        transform.position = Vector3.MoveTowards(transform.position,newpos,Speed*Time.deltaTime*Mathf.Clamp(Vector3.Distance(transform.position, newpos), 0.5f, 5));
    }

    public void instantpan()
    {
        Vector3 newpos = new Vector3(Player.player.transform.position.x + offset.x, transform.position.y, Player.player.transform.position.z + offset.y);
        transform.position = newpos;
    }


}
