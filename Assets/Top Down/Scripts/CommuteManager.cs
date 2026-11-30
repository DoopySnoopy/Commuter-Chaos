using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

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
    public Transform trainArrivePos;
    public Transform trainOffscreenRight;
    public Transform trainOffscreenLeft;
    public float trainSpeed = 14f;

    public SpriteRenderer[] platformDoorRenderers;
    public Color doorsOpenColor = new Color(0.6f, 1f, 0.6f, 1f); // Temporary until doors open sprite applied
    public Color doorsClosedColor = Color.white;

    public Transform player;
    public Transform cameraTransform;
    public Transform trainInteriorSpawn;

    private bool isNearPlatformDoor = false;

    void Start()
    {
        if (platformTrain != null && trainOffscreenRight != null)
            platformTrain.position = trainOffscreenRight.position;

        SetDoorsVisual(false);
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
                trainArrivePos.position,
                trainSpeed * Time.deltaTime
            );
        }
        else if (currentState == CommuteState.TrainDeparting)
        {
            platformTrain.position = Vector3.MoveTowards(
                platformTrain.position,
                trainOffscreenLeft.position,
                trainSpeed * Time.deltaTime
            );
        }
    }

    void HandleStateTrans()
    {
        switch (currentState)
        {
            case CommuteState.TrainArriving:
                if (Vector3.Distance(platformTrain.position, trainArrivePos.position) < 0.05f)
                {
                    platformTrain.position = trainArrivePos.position;
                    currentState = CommuteState.BoardingOpen;
                    stateTime = 8f;
                    SetDoorsVisual(true);
                }
                break;

            case CommuteState.BoardingOpen:
                if (stateTime <= 0f)
                {
                    SetDoorsVisual(false);
                    isNearPlatformDoor = false;
                    totalCommuteTime += missedTrainPenalty;
                    currentState = CommuteState.TrainDeparting;
                }
                break;

            case CommuteState.TrainDeparting:
                if (Vector3.Distance(platformTrain.position, trainOffscreenLeft.position) < 0.05f)
                {
                    platformTrain.position = trainOffscreenRight.position;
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
            SetDoorsVisual(false);
            TeleportPlayer(trainInteriorSpawn.position);
            currentState = CommuteState.SuccessfullyBoarded;
        }
    }

    void SetDoorsVisual(bool isOpen) // temporary until I have an opened door sprite
    {
        if (platformDoorRenderers == null) return;
        foreach (var sr in platformDoorRenderers)
        {
            if (sr != null)
                sr.color = isOpen ? doorsOpenColor : doorsClosedColor;
        }
    }

    void TeleportPlayer(Vector3 targetPos)
    {
        player.position = targetPos;
        if (cameraTransform != null)
        {
            cameraTransform.position = new Vector3(targetPos.x, targetPos.y, cameraTransform.position.z);
        }
    }

    public void SetDoorProximity(string doorTag, bool inside)
    {
        if (doorTag == "PlatformDoor")
            isNearPlatformDoor = inside;
    }
}
