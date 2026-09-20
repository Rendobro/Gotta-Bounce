using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameObject playerObj;
    [SerializeField] private BoxCollider2D playerArms;
    [SerializeField] private float spinSensitivity = 100f;
    private bool usePlayerArms = false;
    private bool autoSpinArms = false;
    private bool running = false;

    void Update()
    {
        if (running)
        {
            if (usePlayerArms)
            {
                ManageArmsVisibility(true);
                SpinArms();
            }
            else
            {
                ManageArmsVisibility(false);
            }
        }

        if (PlayerDead() || Input.GetKeyDown(KeyCode.Escape))
        {
            running = false;
            playerObj.SetActive(false);
            ManageArmsVisibility(false);
        }

        if (LevelCompleted())
        {
            int currentLevelNum = LevelManager.Instance.CurrentLevelNum;
            LevelManager.Instance.ChangeLevel(currentLevelNum + 1);
            if (currentLevelNum + 1 > 0) usePlayerArms = true;
            Debug.Log(usePlayerArms);
            running = false;
        }

        if (running || Input.GetKeyDown(KeyCode.Space) &&
            IsMouseInBox(LevelManager.Instance.startingColliders[LevelManager.Instance.CurrentLevelNum]))
        {
            playerObj.SetActive(true);
            if (!running) playerArms.transform.rotation = Quaternion.identity;
            running = true;
            FollowMouse();
        }
    }

    private bool IsMouseInBox(BoxCollider2D startingCollider)
    {
        Vector3 mousePos = Input.mousePosition;

        mousePos.z = Mathf.Abs(startingCollider.transform.position.z - Camera.main.transform.position.z);

        Vector2 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        bool collides = startingCollider.OverlapPoint(worldPos);
        Debug.Log("collides");
        if (!collides) return false;

        return true;
    }

    private bool IsTouchingPlayerBody(Vector2 center, float radius, BoxCollider2D collider)
    {
        Vector2 closestPoint = collider.ClosestPoint(center);
        float distance = Vector2.Distance(center, closestPoint);
        return distance <= radius;
    }

    private bool IsTouchingPlayerAny(Vector2 center, float radius, BoxCollider2D targetCollider, BoxCollider2D playerArms = null)
    {
        Vector2 closestPoint = targetCollider.ClosestPoint(center);
        float distance = Vector2.Distance(center, closestPoint);

        if (playerArms == null) return distance <= radius;
        return distance <= radius || targetCollider.Distance(playerArms).isOverlapped;
    }

    private void FollowMouse()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        Plane plane = new Plane(Vector3.back, playerObj.transform.position);

        if (plane.Raycast(ray, out float enterDistance))
        {
            Vector3 worldPos = ray.GetPoint(enterDistance);

            playerObj.transform.position = worldPos;
        }
    }

    private void SpinArms()
    {
        if (autoSpinArms)
        {
            float armsSpinSpeed = 100f;
            playerArms.transform.Rotate(0, 0, armsSpinSpeed * Time.deltaTime);
            return;
        }

        int rotateInput = Input.GetKey(KeyCode.A) ? 1 : Input.GetKey(KeyCode.D) ? -1 : 0;

        Debug.Log("rotate input: " + rotateInput);

        playerArms.transform.Rotate(0, 0, rotateInput * spinSensitivity * Time.deltaTime);
    }

    private void ManageArmsVisibility(bool state)
    {
        playerArms.gameObject.SetActive(state);
    }

    private bool PlayerDead()
    {
        if (!running) return false;
        int currentLevelNum = LevelManager.Instance.CurrentLevelNum;
        List<BoxCollider2D> levelColliders = LevelManager.Instance.levelColliders[currentLevelNum].colliders;
        List<BoxCollider2D> boundsCheckColliders = LevelManager.Instance.boundsCheckColliders[currentLevelNum].colliders;
        Vector2 playerCenter = playerObj.transform.position;
        float radius = playerObj.transform.localScale.x * 0.5f;

        bool shouldPerish = true;
        for (int i = 0; i < boundsCheckColliders.Count; i++)
        {
            if (IsTouchingPlayerAny(playerCenter, radius, boundsCheckColliders[i], usePlayerArms ? playerArms : null))
                shouldPerish = false;
        }

        if (shouldPerish) return true;

        for (int i = 0; i < levelColliders.Count; i++)
        {
            if (IsTouchingPlayerAny(playerCenter, radius, levelColliders[i], usePlayerArms ? playerArms : null))
                return true;
        }
        
        return false;
    }

    private bool LevelCompleted()
    {
        if (!running) return false;
        Vector2 playerCenter = playerObj.transform.position;
        float radius = playerObj.transform.localScale.x * 0.5f;
        if (IsTouchingPlayerAny(playerCenter,
        radius,
        LevelManager.Instance.endColliders[LevelManager.Instance.CurrentLevelNum],
        usePlayerArms ? playerArms : null))
        {
            return true;
        }
        return false;
    }
}
