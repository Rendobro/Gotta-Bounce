using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameObject playerObj;
    private bool running = false;

    void Update()
    {
        if (PlayerDead() || Input.GetKeyDown(KeyCode.Escape))
        {
            running = false;
            playerObj.SetActive(false);
        }
        if (LevelCompleted())
        {
            LevelManager.Instance.ChangeLevel(LevelManager.Instance.CurrentLevelNum + 1);
            running = false;
        }
        if (running || Input.GetKeyDown(KeyCode.Space) &&
            IsMouseInBox(LevelManager.Instance.startingColliders[LevelManager.Instance.CurrentLevelNum]))
        {
            Debug.Log("true now");
            playerObj.SetActive(true);
            running = true;
            FollowMouse();
        }
    }

    private bool IsMouseInBox(BoxCollider2D startingCollider)
    {
        Vector3 mousePos = Input.mousePosition;

        // Calculate distance along the Z-axis between camera and target
        mousePos.z = Mathf.Abs(startingCollider.transform.position.z - Camera.main.transform.position.z);

        // Converts to the exact world X/Y position at the target's Z depth
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        bool collides = startingCollider.OverlapPoint(worldPos);
        Debug.Log("collides");
        if (!collides) return false;

        return true;
    }

    private bool IsPlayerTouching(Vector2 center, float radius, BoxCollider2D startingCollider)
    {
        Vector2 closestPoint = startingCollider.ClosestPoint(center);

        // Calculate distance from circle center to that closest point
        float distance = Vector2.Distance(center, closestPoint);

        return distance <= radius;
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

    private bool PlayerDead()
    {
        if (!running) return false;
        List<BoxCollider2D> levelColliders = LevelManager.Instance.levelColliders[LevelManager.Instance.CurrentLevelNum].colliders;
        Vector2 playerCenter = playerObj.transform.position;
        float radius = playerObj.transform.localScale.x * 0.5f;
        for (int i = 0; i < levelColliders.Count; i++)
        {
            if (IsPlayerTouching(playerCenter, radius, levelColliders[i]))
            {
                return true;
            }
        }
        return false;
    }

    private bool LevelCompleted()
    {
        if (!running) return false;
        Vector2 playerCenter = playerObj.transform.position;
        float radius = playerObj.transform.localScale.x * 0.5f;
        if (IsPlayerTouching(playerCenter, radius, LevelManager.Instance.endColliders[LevelManager.Instance.CurrentLevelNum]))
        {
            return true;
        }
        return false;
    }
}
