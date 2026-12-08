using UnityEngine;
using UnityEngine.Tilemaps;

public class Door : MonoBehaviour
{
    public Tilemap platformDoorTile;
    public TileBase openedTile;
    public TileBase closedTile;

    private TilemapRenderer doorRenderer;

    void Awake()
    {
        if (platformDoorTile == null)
        {
            platformDoorTile = GetComponent<Tilemap>();
        }

        if (platformDoorTile != null)
        {
            doorRenderer = platformDoorTile.GetComponent<TilemapRenderer>();
        }
    }

    public void SetVisible(bool isVisible)
    {
        if (doorRenderer != null)
        {
            doorRenderer.enabled = isVisible;
        }
    }

    public void SetOpen(bool isOpen)
    {
        if (platformDoorTile == null) return;

        TileBase targetTile = isOpen ? openedTile : closedTile;

        foreach (Vector3Int pos in platformDoorTile.cellBounds.allPositionsWithin)
        {
            if (platformDoorTile.HasTile(pos))
            {
                platformDoorTile.SetTile(pos, targetTile);
            }
        }
    }

    public bool IsOpened { get; private set; }
    public Sprite openedSprite;
    public bool CanInteract()
    {
        return IsVisible && IsOpened;
    }

    public void Interact()
    {
        if (!CanInteract()) return;
    }

    public bool IsVisible => doorRenderer != null && doorRenderer.enabled;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
