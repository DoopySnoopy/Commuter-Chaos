using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public class CommuteManager : MonoBehaviour
{
    public enum CommuteState
    {
        TrainArriving,
        BoardingOpen,
        TrainDeparting,
        SuccessfullyBoarded
    }

    public CommuteState currentState = CommuteState.TrainArriving;
    public float stateTime = 2f;
    public float totalCommuteTime = 0f;
    public float missedTrainPenalty = 30f; // Haven't implemented fully

    public Transform platformTrain;
    public Vector3 trainArrivePos;
    public float offscreenDist = 75f;
    public Vector3 trainOffscreenRight;
    public Vector3 trainOffscreenLeft;
    public float trainSpeed = 14f;

    public TilemapRenderer[] platformDoorTile;
    public Sprite openedSprite;
    public Sprite closedSprite;

    public Transform player;
    public Transform cameraTransform;

    private bool isNearPlatformDoor = false;

    void Start()
    {
        if (platformTrain != null)
        {
            trainArrivePos = platformTrain.position;

            trainOffscreenRight = trainArrivePos + new Vector3(offscreenDist, 0f, 0f);
            trainOffscreenLeft = trainArrivePos + new Vector3(-offscreenDist, 0f, 0f);

            platformTrain.position = trainOffscreenRight;
        }

        SetDoorsOpen(false);
    }

    void Update()
    {
        if (currentState == CommuteState.SuccessfullyBoarded) return;

        totalCommuteTime += Time.deltaTime;
        stateTime -= Time.deltaTime;

        HandleTrainMov();
        HandleStateTrans();
        HandleInteract();
    }

    void HandleTrainMov()
    {
        if (platformTrain == null) return;

        if (currentState == CommuteState.TrainArriving)
        {
            platformTrain.position = Vector3.MoveTowards(
                platformTrain.position,
                trainArrivePos,
                trainSpeed * Time.deltaTime
            );
        }
        else if (currentState == CommuteState.TrainDeparting)
        {
            platformTrain.position = Vector3.MoveTowards(
                platformTrain.position,
                trainOffscreenLeft,
                trainSpeed * Time.deltaTime
            );
        }
    }

    void HandleStateTrans()
    {
        switch (currentState)
        {
            case CommuteState.TrainArriving:
                if (Vector3.Distance(platformTrain.position, trainArrivePos) < 0.05f)
                {
                    platformTrain.position = trainArrivePos;
                    currentState = CommuteState.BoardingOpen;
                    stateTime = 8f;
                    SetDoorsOpen(true);
                }
                break;

            case CommuteState.BoardingOpen:
                if (stateTime <= 0f)
                {
                    SetDoorsOpen(false);
                    isNearPlatformDoor = false;
                    totalCommuteTime += missedTrainPenalty;
                    currentState = CommuteState.TrainDeparting;
                }
                break;

            case CommuteState.TrainDeparting:
                if (Vector3.Distance(platformTrain.position, trainOffscreenLeft) < 0.05f)
                {
                    platformTrain.position = trainOffscreenRight;
                    currentState = CommuteState.TrainArriving;
                    stateTime = 2f;
                }
                break;
        }
    }

    void HandleInteract()
    {
        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) return;

        // Board the train successfully
        if (currentState == CommuteState.BoardingOpen && isNearPlatformDoor)
        {
            SetDoorsOpen(false);
            SceneManager.LoadScene("Interior");
           currentState = CommuteState.SuccessfullyBoarded;
        }
    }

    void SetDoorsOpen(bool isOpen)
    {
        if (platformDoorTile == null) return;

        TileBase targetTile = isOpen ? openedSprite : closedSprite;

        foreach (var tilemap in platformDoorTile)
        {
            if (tilemap == null) continue;

            // Loop through all painted cells in the tilemap and swap the tile
            BoundsInt bounds = tilemap.cellBounds;
            foreach (var pos in bounds.allPositionsWithin)
            {
                if (tilemap.HasTile(pos))
                {
                    tilemap.SetTile(pos, targetTile);
                }
            }
        }
    }

    public void SetDoorProximity(string doorTag, bool inside)
    {
        if (doorTag == "PlatformDoor")
            isNearPlatformDoor = inside;
    }
}
