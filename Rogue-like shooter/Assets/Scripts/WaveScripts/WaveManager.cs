using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    Vector2 minBoundary;
    Vector2 maxBoundary;
    public static WaveManager Instance;
    [SerializeField] CinemachineVirtualCamera virtualCamera;
    bool isInAnEncounter = false;
    float resetCameraOnPlayerTimer = 2f;
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    private void Update()
    {
        if (PlayerMovement.Instance == null) return;
        if (isInAnEncounter == false && virtualCamera.Follow != PlayerMovement.Instance.transform)
        {
            resetCameraOnPlayerTimer -= Time.deltaTime;
            if (resetCameraOnPlayerTimer < 0)
            {
                ExitEncounter();
                resetCameraOnPlayerTimer = 2f;
            }
        }
    }
    void InitBoundary()
    {
        Camera mainCamera = Camera.main;
        minBoundary = mainCamera.ViewportToWorldPoint(new Vector2(0, 0));
        maxBoundary = mainCamera.ViewportToWorldPoint(new Vector2(1, 1));
    }

    public void EnterEncounter()
    {
        InitBoundary();
        PlayerMovement.Instance.SetIsInAnEncounter(true, minBoundary, maxBoundary);
    }
    public void ExitEncounter()
    {
        if (PlayerMovement.Instance != null)
        {
            virtualCamera.Follow = PlayerMovement.Instance.transform;
            PlayerMovement.Instance.SetIsInAnEncounter(false, Vector2.zero, Vector2.zero);
        }
    }
    public void SetEncounter(bool isInAnEncounter)
    {
        this.isInAnEncounter = isInAnEncounter;
    }
    public bool IsInAnEncounter()
    {
        return isInAnEncounter;
    }
    public Vector2 GetMinBoundary()
    {
        return minBoundary;
    }
    public Vector2 GetMaxBoundary()
    {
        return maxBoundary;
    }
}
