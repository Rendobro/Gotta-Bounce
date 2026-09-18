using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelBoundsContainer", menuName = "Scriptable Objects/LevelBoundsContainer")]
public class LevelBoundsContainerSO : ScriptableObject
{
    [System.Serializable]
    public struct LevelColliderPackage
    {
        public List<BoxCollider2D> colliders;
    }
    public List<BoxCollider2D> startingColliders;
    public List<LevelColliderPackage> levelColliders;
    public List<BoxCollider2D> endColliders;
}
