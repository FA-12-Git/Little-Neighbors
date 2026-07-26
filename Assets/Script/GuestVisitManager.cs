using UnityEngine;
using System.Collections;

public class GuestVisitManager : MonoBehaviour
{
    [SerializeField] private GameObject guestMascot; // ゲスト
    [SerializeField] private float stayDuration = 8f; // 滞在時間（秒）
    [SerializeField] private float outsideOffset = 1f;

    private Camera mainCamera;
    private float leftEdgeX;
    private float rightEdgeX;
    [SerializeField] private float minTimeUntilVisit = 10f;
    [SerializeField] private float maxTimeUntilVisit = 30f;
    [SerializeField] private GameObject mainMascot;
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
            // エラーを表示する
            Debug.LogError(
                "GuestMascotまたはMainMascotが設定されていません"
            );

            // このスクリプトを止める
            enabled = false;

            // Startの処理をここで終える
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
            float waitTime = Random.Range(minTimeUntilVisit, maxTimeUntilVisit);

            yield return new WaitForSeconds(waitTime);

            UpdateScreenEdges();

            UpdateScreenEdges();

            SpawnGuest();

            MascotController guestController =
                guestMascot.GetComponent<MascotController>();

            MascotController mainController =
                mainMascot.GetComponent<MascotController>();

            if (
                guestController != null
                && mainController != null
            )
            {
                guestController.StartApproaching(mainMascot.transform);
                mainController.StartApproaching(guestMascot.transform);
            }
            else
            {
                Debug.LogWarning("MascotControllerが見つかりません");
                guestMascot.SetActive(false);
                continue;
            }

            Debug.Log("ゲストが訪問しました！");

            yield return new WaitUntil(
    () =>
        guestController.currentState
            == MascotController.MascotState.InteractWithFriend
        &&
        mainController.currentState
            == MascotController.MascotState.InteractWithFriend
);

            MascotController.FriendInteraction selectedInteraction =
                (MascotController.FriendInteraction)Random.Range(
                    0,
                    System.Enum.GetValues(
                        typeof(MascotController.FriendInteraction)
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

            yield return new WaitForSeconds(stayDuration);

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

            guestController.StartReturningHome(exitDirection);

            if (exitDirection == Vector2.left)
            {
                yield return new WaitUntil(
                    () => guestMascot.transform.position.x <= exitTargetX
                );
            }
            else
            {
                yield return new WaitUntil(
                    () => guestMascot.transform.position.x >= exitTargetX
                );
            }

            guestMascot.SetActive(false);

            Debug.Log("ゲストが帰りました！");
        }

    }

    void UpdateScreenEdges()
    {
        float halfWidth =
            mainCamera.orthographicSize * mainCamera.aspect;

        leftEdgeX =
            mainCamera.transform.position.x - halfWidth;

        rightEdgeX =
            mainCamera.transform.position.x + halfWidth;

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

        Vector3 spawnPosition = guestMascot.transform.position;
        spawnPosition.x = spawnX;
        guestMascot.transform.position = spawnPosition;

        guestMascot.SetActive(true);
    }
}
