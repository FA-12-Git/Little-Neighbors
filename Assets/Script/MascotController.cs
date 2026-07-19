using UnityEngine;

public class MascotController : MonoBehaviour
{

    public enum MascotState
    {
        Idle,
        Walk,
        ReactToPlayer,
        Sleep,
        ApproachTarget,
        InteractWithFriend,
        ReactWithFriend,
        ReturnHome
    }
    public enum TimePeriod { Morning, Day, Evening, Night }
    public enum FriendInteraction
    {
        Bounce,     // 上下に揺れる
        Sway,       // 左右に揺れる
        StayStill,  // その場で止まる
        SleepTogether // 一緒に眠る
    }

    [Header("Current State")]
    public MascotState currentState = MascotState.Idle;
    private Transform approachTarget;

    [Header("Current Time Period")]
    [SerializeField] private TimePeriod currentTimePeriod;

    [Header("Movement Settings")]
    [SerializeField] private float stopDistance = 1f;
    [SerializeField] private float leftLimit = -7f;
    [SerializeField] private float rightLimit = 7f;
    [SerializeField] private float walkSpeed = 2f;

    [Header("Interaction Settings")]
    [SerializeField] private float interactionMoveAmount = 0.15f;
    [SerializeField] private float interactionMoveSpeed = 5f;

    private FriendInteraction currentFriendInteraction;
    private float interactionBaseX;
    private float interactionBaseY;

    private float stateTimer = 0f;
    private float timeToNextAction = 2f;

    private Vector2 walkDirection;
    private MascotController interactionPartner;

    void Start()
    {
        UpdateTimePeriod();
    }

    void Update()
    {
        stateTimer += Time.deltaTime;

        if (
    stateTimer >= timeToNextAction
    && currentState != MascotState.ApproachTarget
    && currentState != MascotState.InteractWithFriend
    && currentState != MascotState.ReactWithFriend
    && currentState != MascotState.ReturnHome
)
        {
            DecideNextAction();
            stateTimer = 0f;
        }
        switch (currentState)
        {
            case MascotState.Idle:
                break;

            case MascotState.Walk:
                Vector3 nextPosition =
                    transform.position
                    + (Vector3)(walkDirection * walkSpeed * Time.deltaTime);

                if (nextPosition.x < leftLimit)
                {
                    walkDirection = Vector2.right;
                }
                else if (nextPosition.x > rightLimit)
                {
                    walkDirection = Vector2.left;
                }

                transform.Translate(
                    walkDirection * walkSpeed * Time.deltaTime
                );
                break;

            case MascotState.ReactToPlayer:
                // 反応中は移動しない
                break;

            case MascotState.Sleep:
                break;

            case MascotState.ApproachTarget:
                ApproachTarget();
                break;

            case MascotState.InteractWithFriend:
                PerformFriendInteraction();
                break;

            case MascotState.ReactWithFriend:
                PerformSharedTouchReaction();
                break;

            case MascotState.ReturnHome:
                transform.Translate(
                    walkDirection * walkSpeed * Time.deltaTime
                );
                break;
        }
    }

    void UpdateTimePeriod()
    {
        int currentHour = System.DateTime.Now.Hour;
        if (currentHour >= 6 && currentHour < 12)
        {
            currentTimePeriod = TimePeriod.Morning;
        }
        else if (currentHour >= 12 && currentHour < 18)
        {
            currentTimePeriod = TimePeriod.Day;
        }
        else if (currentHour >= 18 && currentHour < 23)
        {
            currentTimePeriod = TimePeriod.Evening;
        }
        else
        {
            currentTimePeriod = TimePeriod.Night;
        }

        Debug.Log("現在の時間帯: " + currentHour + "時, " + currentTimePeriod);
    }

    void DecideNextAction()
    {
        int sleepChance;

        switch (currentTimePeriod)
        {
            case TimePeriod.Morning:
                sleepChance = 10;
                break;

            case TimePeriod.Day:
                sleepChance = 10;
                break;

            case TimePeriod.Evening:
                sleepChance = 30;
                break;

            case TimePeriod.Night:
                sleepChance = 70;
                break;

            default:
                sleepChance = 10;
                break;
        }

        int randomValue = Random.Range(0, 100);

        if (randomValue < sleepChance)
        {
            currentState = MascotState.Sleep;
            timeToNextAction = Random.Range(5f, 10f);
        }
        else
        {
            int normalAction = Random.Range(0, 2);

            if (normalAction == 0)
            {
                currentState = MascotState.Idle;
                timeToNextAction = Random.Range(2f, 4f);
            }
            else
            {
                currentState = MascotState.Walk;

                float randomDir = Random.Range(0, 2) == 0 ? 1f : -1f;
                walkDirection = new Vector2(randomDir, 0f);

                timeToNextAction = Random.Range(2f, 5f);
            }
        }

        Debug.Log(
            "時間帯: " + currentTimePeriod
            + " / Sleep確率: " + sleepChance
            + "% / 選択状態: " + currentState
        );
    }

    void ApproachTarget()
    {
        if (approachTarget == null)
        {
            currentState = MascotState.Idle;
            return;
        }

        float distance = Vector2.Distance(transform.position, approachTarget.position);

        if (distance <= stopDistance)
        {
            interactionBaseX = transform.position.x;
            interactionBaseY = transform.position.y;

            currentState = MascotState.InteractWithFriend;
            stateTimer = 0f;
            timeToNextAction = 3f;

            Debug.Log(name + "が相手の近くに到着しました");

            return;
        }

        if (approachTarget.position.x > transform.position.x)
        {
            walkDirection = Vector2.right;
        }
        else
        {
            walkDirection = Vector2.left;
        }

        transform.Translate(
            walkDirection * walkSpeed * Time.deltaTime
        );

    }

    void PerformFriendInteraction()
    {
        switch (currentFriendInteraction)
        {
            case FriendInteraction.Bounce:
                PerformBounce();
                break;

            case FriendInteraction.Sway:
                PerformSway();
                break;

            case FriendInteraction.StayStill:
                PerformStayStill();
                break;

            case FriendInteraction.SleepTogether:
                PerformSleepTogether();
                break;
        }

    }

    void PerformBounce()
    {
        float newY =
            interactionBaseY
            + Mathf.Sin(Time.time * interactionMoveSpeed)
            * interactionMoveAmount;

        Vector3 newPosition = transform.position;
        newPosition.y = newY;
        transform.position = newPosition;
    }

    void PerformSway()
    {
        float newX =
            interactionBaseX
            + Mathf.Sin(Time.time * interactionMoveSpeed)
            * interactionMoveAmount;

        Vector3 newPosition = transform.position;
        newPosition.x = newX;
        transform.position = newPosition;
    }

    void PerformStayStill()
    {
        // 現段階では何もしない
    }

    void PerformSleepTogether()
    {
        // 将来ここで睡眠アニメーションを再生する
    }

    void ResetInteractionPosition()
    {
        Vector3 resetPosition = transform.position;
        resetPosition.x = interactionBaseX;
        resetPosition.y = interactionBaseY;
        transform.position = resetPosition;
    }


    public void ReactToTouch()
    {
        if (
        currentState == MascotState.ApproachTarget
        || currentState == MascotState.ReturnHome
    )
        {
            Debug.Log(
                name + "は移動イベント中なのでタッチに反応しません"
            );

            return;
        }

        if (currentState == MascotState.ReactWithFriend)
        {
            return;
        }

        if (currentState == MascotState.InteractWithFriend)
        {
            StartSharedTouchReaction();

            if (interactionPartner != null)
            {
                interactionPartner.StartSharedTouchReaction();
            }

            return;
        }

        currentState = MascotState.ReactToPlayer;
        stateTimer = 0f;
        timeToNextAction = 1.5f;

        Debug.Log(
            name + "が触れられて反応しています"
        );
    }

    public void StartWalking(Vector2 direction)
    {
        currentState = MascotState.Walk;
        walkDirection = direction;
        stateTimer = 0f;
        timeToNextAction = 2f;
    }

    public void StartFriendInteraction(
    FriendInteraction interaction,
    MascotController partner
)
    {
        currentFriendInteraction = interaction;
        interactionPartner = partner;

        interactionBaseX = transform.position.x;
        interactionBaseY = transform.position.y;

        currentState = MascotState.InteractWithFriend;
        stateTimer = 0f;

        Debug.Log(
            name
            + "の交流アクション: "
            + currentFriendInteraction
        );
    }

    public void StartApproaching(Transform target)
    {
        if (target == null)
        {
            Debug.LogWarning(name + "の接近対象が設定されていません");
            return;
        }

        approachTarget = target;
        currentState = MascotState.ApproachTarget;
        stateTimer = 0f;

        Debug.Log(name + "が近づいています");
    }

    public void EndFriendInteraction()
    {
        ResetInteractionPosition();

        approachTarget = null;
        interactionPartner = null;

        stateTimer = 0f;
        DecideNextAction();

        Debug.Log(name + "が交流を終了しました");
    }

    public void StartReturningHome(Vector2 direction)
    {
        walkDirection = direction;
        currentState = MascotState.ReturnHome;
        stateTimer = 0f;

        Debug.Log(name + "が帰り始めました");
    }

    void PerformSharedTouchReaction()
    {
        float newY =
            interactionBaseY
            + Mathf.Sin(Time.time * interactionMoveSpeed * 2f)
            * interactionMoveAmount;

        Vector3 newPosition = transform.position;
        newPosition.y = newY;
        transform.position = newPosition;

        if (stateTimer >= timeToNextAction)
        {
            ResetInteractionPosition();

            currentState = MascotState.InteractWithFriend;
            stateTimer = 0f;

            Debug.Log(name + "が交流へ戻りました");
        }
    }

    public void StartSharedTouchReaction()
    {
        if (currentState != MascotState.InteractWithFriend)
        {
            return;
        }

        interactionBaseX = transform.position.x;
        interactionBaseY = transform.position.y;

        currentState = MascotState.ReactWithFriend;
        stateTimer = 0f;
        timeToNextAction = 1.5f;

        Debug.Log(name + "が友達と一緒に反応しています");
    }

}
