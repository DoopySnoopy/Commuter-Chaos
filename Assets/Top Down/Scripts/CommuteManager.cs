using System.Collections.Generic;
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

    public Transform platformTrain;
    public Vector3 trainArrivePos;
    public float offscreenDist = 75f;
    public Vector3 trainOffscreenRight;
    public Vector3 trainOffscreenLeft;
    public float trainSpeed = 14f;

    public Door platformDoor;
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
        if (platformDoor != null)
        {
            platformDoor.SetVisible(false);
            platformDoor.SetOpen(false);
        }
    }

    void Update()
    {
        if (currentState == CommuteState.SuccessfullyBoarded) return;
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
                    if (platformDoor != null)
                    {
                        platformDoor.SetVisible(true);
                        platformDoor.SetOpen(true);
                    }

                }
                break;

            case CommuteState.BoardingOpen:
                if (stateTime <= 0f)
                {
                    if (platformDoor != null)
                    {
                        platformDoor.SetVisible(false);
                        platformDoor.SetOpen(false);
                    }
                    isNearPlatformDoor = false;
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
            if (platformDoor != null)
            {
                platformDoor.SetOpen(false);
            }
            SceneManager.LoadScene("Interior");
           currentState = CommuteState.SuccessfullyBoarded;
        }
    }

    public void SetDoorProximity(string doorTag, bool inside)
    {
        if (doorTag == "PlatformDoor")
            isNearPlatformDoor = inside;
    }
}
