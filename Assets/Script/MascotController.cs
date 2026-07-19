using UnityEngine;

public class MascotController : MonoBehaviour
{
    
    public enum MascotState {Idle, Walk}
    [Header("Current State")]
    public MascotState curenntState = MascotState.Idle;

    private float stateTimer = 0f;
    private float timeToNextAction = 2f;
    public float walkSpeed = 2f;
    private Vector2 walkDirection;

    void Update()
    {
        stateTimer += Time.deltaTime;

        if (stateTimer >= timeToNextAction)
        {
            DecideNextAction();
            stateTimer = 0f;
        }
        switch (curenntState)
        {
            case MascotState.Idle:
                // Idle state logic
                break;
            case MascotState.Walk:
                transform.Translate(walkDirection * walkSpeed * Time.deltaTime);
                break;
        }
    }

    void DecideNextAction()
    {
        int randomAction = Random.Range(0,2);
        curenntState = (MascotState)randomAction;

        if ( curenntState == MascotState.Walk)
        {
            float randomDir = Random.Range(0,2) == 0 ? 1f: -1f;
            walkDirection = new Vector2(randomDir, 0);
        }

        timeToNextAction = Random.Range(2f, 4f);
        Debug.Log("今の状態:"+curenntState);

    }

}
