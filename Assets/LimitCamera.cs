using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LimitCamera : MonoBehaviour
{
    public Transform player; // Tham chiếu tới nhân vật

    void LateUpdate()
    {
        Vector3 newPosition = player.position;
        newPosition.z = transform.position.z; // Giữ nguyên giá trị Z của Minimap Camera
        transform.position = newPosition;
    }
}
