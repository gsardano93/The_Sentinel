using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class TriggerBossFight : MonoBehaviour
{
    [SerializeField] float lineCheck;

    [SerializeField] LayerMask whatIsPlayer;
    bool hasBeenActivated;
    TheSentinel theSentinel;
    void Awake()
    {
        theSentinel = FindObjectOfType<TheSentinel>();
    }
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Physics2D.Raycast(transform.position, Vector2.down, lineCheck, whatIsPlayer) ||
        Physics2D.Raycast(transform.position, Vector2.up, lineCheck, whatIsPlayer))
        {
            if (!hasBeenActivated)
            {
                CinemachineVirtualCamera camera = FindObjectOfType<CinemachineVirtualCamera>();
                camera.Follow = transform;
                hasBeenActivated = true;
                WaveManager.Instance.SetEncounter(true);
                theSentinel.StartIntro();
            }
        }
    }
    void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -lineCheck));
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, lineCheck));
    }
}
