using UnityEngine;
using System.Collections;

public class GuestVisitManager : MonoBehaviour
{
    [Header("Mascot Settings")]
    [SerializeField] private GameObject guestMascot;
    [SerializeField] private GameObject mainMascot;

    [Header("Visit Settings")]
    [SerializeField] private float stayDuration = 8f;
    [SerializeField] private float minTimeUntilVisit = 10f;
    [SerializeField] private float maxTimeUntilVisit = 30f;
    [SerializeField] private float bottomSpawnY = -3f;
    [SerializeField] private float topSpawnY = 3f;

    [Header("Screen Settings")]
    [SerializeField] private float outsideOffset = 1f;

    private Camera mainCamera;
    private float leftEdgeX;
    private float rightEdgeX;
    private float guestHalfWidth;

    void Start()
    {
        mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogError("Main Cameraが見つかりません");
            enabled = false;
            return;
        }

        if (guestMascot == null || mainMascot == null)
        {
            Debug.LogError(
                "GuestMascotまたはMainMascotが設定されていません"
            );

            enabled = false;
            return;
        }

        UpdateScreenEdges();

        SpriteRenderer guestRenderer =
            guestMascot.GetComponent<SpriteRenderer>();

        if (guestRenderer != null)
        {
            guestHalfWidth = guestRenderer.bounds.extents.x;
        }
        else
        {
            guestHalfWidth = 0.5f;

            Debug.LogWarning(
                "GuestMascotのSpriteRendererが見つかりません"
            );
        }

        guestMascot.SetActive(false);

        StartCoroutine(VisitRoutine());
    }

    IEnumerator VisitRoutine()
    {
        while (true)
        {
            float waitTime =
                Random.Range(
                    minTimeUntilVisit,
                    maxTimeUntilVisit
                );

            yield return new WaitForSeconds(waitTime);

            UpdateScreenEdges();
            SpawnGuest();

            MascotController guestController =
                guestMascot.GetComponent<MascotController>();

            MascotController mainController =
                mainMascot.GetComponent<MascotController>();

            bool approachStarted =
                StartApproach(
                    guestController,
                    mainController
                );

            if (!approachStarted)
            {
                guestMascot.SetActive(false);
                continue;
            }

            Debug.Log("ゲストが訪問しました！");

            yield return StartCoroutine(
                StartInteraction(
                    guestController,
                    mainController
                )
            );

            yield return StartCoroutine(
                ReturnGuestHome(
                    guestController,
                    mainController
                )
            );
        }
    }

    void UpdateScreenEdges()
    {
        float halfWidth =
            mainCamera.orthographicSize
            * mainCamera.aspect;

        leftEdgeX =
            mainCamera.transform.position.x
            - halfWidth;

        rightEdgeX =
            mainCamera.transform.position.x
            + halfWidth;

        Debug.Log(
            "画面端 左: " + leftEdgeX
            + " / 右: " + rightEdgeX
        );
    }

    void SpawnGuest()
    {
        float spawnX;

        if (Random.Range(0, 2) == 0)
        {
            spawnX =
                leftEdgeX
                - guestHalfWidth
                - outsideOffset;
        }
        else
        {
            spawnX =
                rightEdgeX
                + guestHalfWidth
                + outsideOffset;
        }

        Vector3 spawnPosition =
            guestMascot.transform.position;

        spawnPosition.x = spawnX;
        spawnPosition.y =
            Random.Range(bottomSpawnY, topSpawnY);

        guestMascot.transform.position =
            spawnPosition;

        guestMascot.SetActive(true);
    }

    bool StartApproach(
        MascotController guestController,
        MascotController mainController
    )
    {
        if (
            guestController == null
            || mainController == null
        )
        {
            Debug.LogWarning(
                "MascotControllerが見つかりません"
            );

            return false;
        }

        guestController.StartApproaching(
            mainMascot.transform
        );

        mainController.StartApproaching(
            guestMascot.transform
        );

        return true;
    }

    IEnumerator StartInteraction(
        MascotController guestController,
        MascotController mainController
    )
    {
        yield return new WaitUntil(
            () =>
                guestController.currentState
                    == MascotController.MascotState.InteractWithFriend
                &&
                mainController.currentState
                    == MascotController.MascotState.InteractWithFriend
        );

        MascotController.FriendInteraction selectedInteraction =
            (MascotController.FriendInteraction)
            Random.Range(
                0,
                System.Enum.GetValues(
                    typeof(
                        MascotController.FriendInteraction
                    )
                ).Length
            );

        guestController.StartFriendInteraction(
            selectedInteraction,
            mainController
        );

        mainController.StartFriendInteraction(
            selectedInteraction,
            guestController
        );

        Debug.Log(
            "交流を開始しました！ 種類: "
            + selectedInteraction
        );
    }

    IEnumerator ReturnGuestHome(
        MascotController guestController,
        MascotController mainController
    )
    {
        yield return new WaitForSeconds(
            stayDuration
        );

        mainController.EndFriendInteraction();
        guestController.EndFriendInteraction();

        UpdateScreenEdges();

        Vector2 exitDirection;
        float exitTargetX;

        if (
            guestMascot.transform.position.x
            < mainCamera.transform.position.x
        )
        {
            exitDirection = Vector2.left;

            exitTargetX =
                leftEdgeX
                - guestHalfWidth
                - outsideOffset;
        }
        else
        {
            exitDirection = Vector2.right;

            exitTargetX =
                rightEdgeX
                + guestHalfWidth
                + outsideOffset;
        }

        guestController.StartReturningHome(
            exitDirection
        );

        if (exitDirection == Vector2.left)
        {
            yield return new WaitUntil(
                () =>
                    guestMascot.transform.position.x
                    <= exitTargetX
            );
        }
        else
        {
            yield return new WaitUntil(
                () =>
                    guestMascot.transform.position.x
                    >= exitTargetX
            );
        }

        guestMascot.SetActive(false);

        Debug.Log("ゲストが帰りました！");
    }
}