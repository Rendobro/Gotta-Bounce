using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [System.Serializable]
    public struct LevelColliderPackage
    {
        [SerializeField] public List<BoxCollider2D> colliders;
    }
    public List<BoxCollider2D> startingColliders;
    public List<LevelColliderPackage> boundsCheckColliders;
    public List<LevelColliderPackage> levelColliders;
    public List<BoxCollider2D> endColliders;
    public static LevelManager Instance { get; private set; }
    public int CurrentLevelNum { get; private set; } = 0;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("LevelManager already found in scene.\nDestroying current instance...");
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void ChangeLevel(int newLevelNum)
    {
        CurrentLevelNum = newLevelNum;
        Transform cameraT = Camera.main.transform;
        float cameraXDistancePerLevel = 20f;
        cameraT.position =  cameraXDistancePerLevel * newLevelNum * Vector3.right 
        + cameraT.position.z * Vector3.forward;
    }
}
