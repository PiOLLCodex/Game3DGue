using UnityEngine;

using UnityEngine;

public class FirstPersonCamera : MonoBehaviour
{
    public Transform playerHead; // Masukkan tulang kepala (Head) si Swat ke sini
    public Vector3 offset = new Vector3(0f, 0.1f, 0.2f); // Sedikit di depan mata karakter

    void LateUpdate()
    {
        if (playerHead == null) return;

        // Kamera mengikuti posisi kepala karakter secara persis
        transform.position = playerHead.position + playerHead.TransformDirection(offset);
        
        // Kamera mengikuti arah pandangan kepala si Swat
        transform.rotation = playerHead.rotation;
    }
}