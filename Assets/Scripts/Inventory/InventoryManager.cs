using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;   
using static GameManager;

public class InventoryManager: MonoBehaviour
{
    [Header("Inventory Logic")]
    //public int numberOfSlots = 10;
    private InventorySlot[,] inventorySlots;
    [SerializeField] private GameObject slotsParent;

    Image[,] inventoryImageSlots;

    [SerializeField] private Vector2Int inventorydimensions=new Vector2Int(5,2);


    
    //public LayerMask itemLayer;
    [SerializeField] public float pickupRadius = 1.5f;
    //public float checkInteval = 0.2f;
    //private float nextCheckTime = 0f;

    public static InventoryManager instance;

    Vector3[] slotpositions;
    float slotheight=-1;
    float slotwidth=-1;


    public void Awake()
    {
        instance = this;
        inventorySlots = new InventorySlot[inventorydimensions.x, inventorydimensions.y];
        EventTrigger[] tempimage = slotsParent.GetComponentsInChildren<EventTrigger>();
        emptybackground = tempimage[0].GetComponent<Image>().sprite;
        slotpositions = new Vector3[tempimage.Length];
        inventoryImageSlots = new  Image[inventorydimensions.x, inventorydimensions.y];
        int count = 0;
        for (int y = 0; y < inventorydimensions.y; y++)
        {
            for (int x = 0; x < inventorydimensions.x; x++)
            {
                inventoryImageSlots[x, y] = tempimage[count].GetComponent<Image>();
                inventorySlots[x, y] = new InventorySlot();
                slotpositions[count] = inventoryImageSlots[x, y].GetComponent<RectTransform>().position;
                if (slotheight < 0)
                {
                    RectTransform rectTransform = inventoryImageSlots[x, y].GetComponent<RectTransform>();
                    slotheight = rectTransform.sizeDelta.y;
                    slotwidth = rectTransform.sizeDelta.x;
                }
                count++;
            }
        }
    }

    public void Start()
    {
        foreach (Image slotImage in inventoryImageSlots)
        {
            GameObject slotObject = slotImage.gameObject;
            EventTrigger trigger = slotObject.GetComponent<EventTrigger>();

            //EventTrigger.Entry entryDrag = new EventTrigger.Entry();

            //entryDrag.eventID = EventTriggerType.Move;

            //entryDrag.callback.AddListener((data) => OnHover((PointerEventData)data));

            EventTrigger.Entry entryPointerDown = new EventTrigger.Entry();
            entryPointerDown.eventID= EventTriggerType.PointerDown;
            entryPointerDown.callback.AddListener((data) => OnPointerDown((PointerEventData)data));

            //trigger.triggers.Add(entryDrag);
            trigger.triggers.Add(entryPointerDown);
        }
    }

    private void Update()
    {
        DoDrag();
        ShowInventory();
    }

    public bool AddItem(ItemScriptableObject _item)
    {
        bool itemfound=false;
        for (int y = 0; y < inventorydimensions.y; y++)
        {
            for (int x = 0; x < inventorydimensions.x; x++)
            {
                if (inventorySlots[x, y].isEmpty)
                {
                    inventorySlots[x,y].itemDataSlot= _item;
                    inventorySlots[x, y].isEmpty=false;
                    itemfound=true;
                    UpdateImages();
                    return true;
                }
            }
            if (itemfound) break;
        }
        return false;
    }

    private void swapitems(Vector2Int from, Vector2Int to)
    {
        InventorySlot temp = inventorySlots[from.x,from.y];
        inventorySlots[from.x, from.y] = inventorySlots[to.x, to.y];
        inventorySlots[to.x,to.y]= temp;
        UpdateImages();
    }


    public void ClearInventory()
    {
        for (int y = 0; y < inventorydimensions.y; y++)
        {
            for (int x = 0; x < inventorydimensions.x; x++)
            {
                if (!inventorySlots[x, y].isEmpty)
                {
                    RemoveItem(new Vector2Int(x, y));
                }
            }
        }
    }


    bool isDragging = false;
    Vector2Int dragStartIndex;
    RectTransform beingdragged = null;
    Vector3 startposition;
    private Sprite emptybackground;
    public bool AllowUse = true;
    public void OnPointerDown(PointerEventData data)
    {
        if (data.button == PointerEventData.InputButton.Left)
        {

            if (!isDragging)
            {
                beingdragged = data.pointerCurrentRaycast.gameObject.GetComponent<RectTransform>();
                dragStartIndex = SlotObjectToSlotIndex(beingdragged.gameObject);                
                beingdragged.transform.parent.SetAsLastSibling();
                if (dragStartIndex == new Vector2Int(-1, -1)) return;
                if (inventorySlots[dragStartIndex.x, dragStartIndex.y].isEmpty) return;
                isDragging = true;
                startposition = beingdragged.GetComponent<RectTransform>().position;
            }
            else
            {

                Vector2Int swapindex = PosToSlotObject(data.position);
                if(swapindex==new Vector2Int(-1, -1))
                {
                    ThrowItem(dragStartIndex, Player.player.transform.position +Player.player.transform.right*pickupRadius*1.5f);
                    StopDrag();
                }
                else
                if (swapindex != dragStartIndex)
                {
                    StopDrag();
                    swapitems(dragStartIndex, swapindex);
                }
                else
                if (swapindex == dragStartIndex)
                {
                    StopDrag();
                }
                
            }
            
        }
        
        if (data.button == PointerEventData.InputButton.Right && AllowUse)
        {
            Vector2Int index = PosToSlotObject(data.position);
            if (index == new Vector2Int(-1, -1)) return;
            InventorySlot pressedslot = inventorySlots[index.x,index.y];
            print(index);
            if (!pressedslot.isEmpty)
            {
                
                print("Clicked slot is occupied");
                pressedslot.itemDataSlot.OnUse();
                if (pressedslot.itemDataSlot.Consumedonuse) RemoveItem(index);
            }
            else print("Clicked Slot is empty");
        }
    }

    void DoDrag()
    {
        if (!isDragging) return;
        Vector3 draggingto= new Vector3(0,0,-10) + Input.mousePosition;
        beingdragged.position = draggingto;
    }

    void StopDrag()
    {
        isDragging = false;
        beingdragged.position = startposition;
        beingdragged.SetAsFirstSibling();
    }

/*    public void OnHover(PointerEventData data)
    {
        if (!isDragging) return;
        beingdragged.position = Input.mousePosition;
    }*/

    public void ThrowItem(Vector2Int itemIndex,Vector3 position)
    {
        InventorySlot item = inventorySlots[itemIndex.x,itemIndex.y];
        Item.SpawnItem(item.itemDataSlot, position);
        inventorySlots[itemIndex.x, itemIndex.y] = new InventorySlot();
        UpdateImages();
    }

    public void RemoveItem(Vector2Int index)
    {
        inventorySlots[index.x,index.y].itemDataSlot=null;
        inventorySlots[index.x, index.y].isEmpty = true;
        UpdateImages();
    }

    void ShowInventory()
    {
        if (forceshowinventory) return;
        if (Input.GetKey(KeyCode.Tab)&& Instance.CurrentState == GameState.Playing)
        {
            Instance.ChangeState(GameState.Inventory);

        }else if (!Input.GetKey(KeyCode.Tab)&& Instance.CurrentState == GameState.Inventory)
        {
            Instance.ChangeState(GameState.Playing);
            if (isDragging)
            {
                StopDrag();
            }

        }
    }
    bool forceshowinventory = false;
    public void ForceSetShowInventory(bool showInventory)
    {
        Instance.ChangeState( showInventory ? GameState.Inventory : GameState.Playing);
        forceshowinventory = showInventory;
        if (isDragging)
        {
            StopDrag();
        }
    }

    public void RemoveItem(string item_name)
    {
        for (int y = 0; y < inventorydimensions.y; y++)
        {
            for (int x = 0; x < inventorydimensions.x; x++)
            {
                if (!inventorySlots[x,y].isEmpty &&inventorySlots[x,y].itemDataSlot.name == item_name)
                {
                    RemoveItem(new Vector2Int(x,y));
                    return;
                }
            }
        }
    }

    public bool ContainsItem(string item_name)
    {
        for (int y = 0; y < inventorydimensions.y; y++)
        {
            for (int x = 0; x < inventorydimensions.x; x++)
            {
                if (!inventorySlots[x, y].isEmpty && inventorySlots[x, y].itemDataSlot.itemName == item_name) return true;
            }
        }
        return false;
    }

    public bool ContainsItem(ItemType type)
    {
        for (int y = 0; y < inventorydimensions.y; y++)
        {
            for (int x = 0; x < inventorydimensions.x; x++)
            {
                if (!inventorySlots[x, y].isEmpty && inventorySlots[x, y].itemDataSlot.type == type) return true;
            }
        }
        return false;
    }

    private Vector2Int PosToSlotObject(Vector3 position)
    {
        int slotsnumber = inventorydimensions.x * inventorydimensions.y;
        Vector2 pointrange1 = new Vector2(-slotwidth/2,-slotheight/2);
        Vector2 pointrange2 = new Vector2(slotwidth/2,slotheight/2);
        int count = 0;
        for (int y = 0; y < inventorydimensions.y; y++)
        {
            for (int x = 0; x < inventorydimensions.x; x++)
            {
                if (PointInRangeCheck(position, (Vector2)slotpositions[count] + pointrange1, (Vector2)slotpositions[count] + pointrange2))
                {
                    return new Vector2Int(x, y);
                }
                count++;
            }
        }
        return new Vector2Int(-1, -1);
    }
    bool PointInRangeCheck(Vector2 point, Vector2 range1, Vector2 range2) //ѕровер€ет находитьс€ ли точка( Vector2 ) в пределах диапазона
    {
        //print(point);
        //print(range1);
        //print(range2);
        return (point.x >= range1.x && point.y >= range1.y) &&
               (point.x <= range2.x && point.y <= range2.y);
    }

    private Vector2Int SlotObjectToSlotIndex(GameObject gameObject)
    {
        Image image=null;
        if(gameObject != null)
            image = gameObject.GetComponent<Image>();
        if (image == null) return new Vector2Int(-1, -1);
        for (int y = 0; y < inventorydimensions.y; y++)
        {
            for (int x = 0; x < inventorydimensions.x; x++)
            {
                if (image == inventoryImageSlots[x, y]) return new Vector2Int(x, y);
            }
        }
        return new Vector2Int(-1,-1);
    }


    void UpdateImages()
    {
        for (int y = 0; y < inventorydimensions.y; y++)
        {
            for (int x = 0; x < inventorydimensions.x; x++)
            {
                InventorySlot slot = inventorySlots[x, y];
                if (!slot.isEmpty)
                {
                    inventoryImageSlots[x, y].sprite = inventorySlots[x, y].itemDataSlot.ItemImage; 
                    inventoryImageSlots[x, y].color = new Color(1,1,1, 1);
                }
                else
                {
                    inventoryImageSlots[x, y].sprite = emptybackground;
                    inventoryImageSlots[x, y].color = new Color(0,0,0, 0.3921569f);
                }
            }
        }
    }

}
