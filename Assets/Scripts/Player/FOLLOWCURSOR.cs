using UnityEngine;

public class FOLLOWCURSOR : MonoBehaviour
{
    //public MeshCollider Plane;
    public LineRenderer linerenderer;
    public Entity player;
    float StartingY;
    //private float Pivot;
    // Update is called once per frame
    private void Start()
    {
        StartingY=transform.position.y;
        player = Player.player;
        Player.player.Cursor = transform;
        //Pivot=Plane.transform.position.y+.02f;
    }
    void Update()
    {
        MoveCursor();
    }

    private void MoveCursor()
    {
        RaycastHit hit;
        int layermask = 1 << 9;
        Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out hit, 100, layermask);
        if (hit.collider)
            transform.position = new Vector3(hit.point.x, StartingY, hit.point.z);
        if(!Player.player.isRun)DrawLine();
        else
        {
            HideLine();
        }
    }

    private void DrawLine()
    {
        if (Player.player.currentgun.IsUsable && Input.GetMouseButton(1))
        {
            if (!linerenderer.enabled)
                linerenderer.enabled = true;
            linerenderer.SetPosition(0, transform.position);
            Vector3 newposition = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);
            linerenderer.SetPosition(1, newposition);
        }
        else
            HideLine();
    }

    private void HideLine()
    {
        linerenderer.enabled = false;
    }
}
