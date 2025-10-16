using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public Transform target; // Игрок
    public Vector3 offset = new Vector3(0f, 0f, 0f); // Смещение камеры

    void LateUpdate()
    {
        if (target != null)
        {
            transform.position = target.position + offset;
        }
    }
}

