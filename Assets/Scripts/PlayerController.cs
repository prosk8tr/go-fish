using System;
using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public TiltInput input;
    public float force = 20f; // max applicable force, in m/s
    Rigidbody rb;
    public CalculateYaw calcYaw;
    AudioSource audioSource;
    public AudioClip dieSound;
    public GameManager gameManager;
    public Vector3 RespawnPosition { get; set; }
    public Collider ballCollider;
    public CameraController cameraController;
    public RotatePlayerModel playerModel;
    public float dieWait = 1f;
    public float slowDownScale = 0.95f;
    public Boolean isDying = false;

    // Awake rather than Start, so setup still runs if movement is disabled before the first frame
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        RespawnPosition = transform.position;
    }

    void FixedUpdate()
    {
        Vector2 tiltStrength = input.TiltStrength;
        Vector3 movement = new Vector3(tiltStrength.x, 0f, tiltStrength.y);
        Quaternion direction = Quaternion.Euler(0f, calcYaw.Yaw, 0f);

        rb.AddForce(direction * movement * force, ForceMode.Acceleration);
    }

    public void Die()
    {
        if (isDying) return;
        isDying = true;
        ballCollider.enabled = false;
        if (!gameManager.isGameStarted)
        {
            StopBall();
            TeleportTo(RespawnPosition);
            ballCollider.enabled = true;
            isDying = false;
            return;
        }
        audioSource.PlayOneShot(dieSound);
        gameManager.timer.StopTimer();
        StartCoroutine("RespawnPlayer");
    } 

    public void FreezeControls()
    {
        DisableMovement();
    }

    public void DisableMovement()
    {
        enabled = false;
        input.acceptInput = false;
        calcYaw.frozen = true;
    }

    public void EnableControls()
    {
        input.acceptInput = true;
        calcYaw.frozen = false;
        enabled = true;
    }

    public void ResetToRespawn()
    {
        TeleportTo(RespawnPosition);
        StopBall();
        ResetOrientation();
        cameraController.enabled = true;
    }

    public void ResetOrientation()
    {
        calcYaw.ResetYaw();
        playerModel.ResetRotation();
    }

    IEnumerator RespawnPlayer()
    {
        yield return new WaitForSeconds(dieWait);
        gameManager.LoseLife();
        ballCollider.enabled = true;
        if (gameManager.OutOfLives)
        {
            gameManager.GameOver();
            yield break;
        }
        TeleportTo(RespawnPosition);
        StopBall();
        ResetOrientation();
        gameManager.timer.ResetTimer();
        gameManager.timer.StartTimer();
        isDying = false;
    }

    public void SlowDown()
    {
        rb.linearVelocity *= slowDownScale;
        rb.angularVelocity *= slowDownScale;
    }

    void TeleportTo(Vector3 position)
    {
        rb.position = position;
        transform.position = position;
        Physics.SyncTransforms(); // Make sure the transform isn't overriden by the physics, which can cause the player to not teleport to game start
    }

    void StopBall()
    {
        rb.angularVelocity = Vector3.zero;
        rb.linearVelocity = Vector3.zero;
    }
}
