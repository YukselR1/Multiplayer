using UnityEngine;
using Unity.Netcode;

public class PlayerMovement : NetworkBehaviour
{
    public float movementSpeed = 5f;

    void Update()
    {
        // Sadece kendi karakterimizi hareket ettiririz
        if (!IsOwner) return;

        // WASD veya ok tuþlarý ile hareket
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        Vector3 moveDirection = new Vector3(horizontalInput, 0, verticalInput);

        // Transform ile basit hareket (CharacterController gerekmez)
        transform.Translate(moveDirection * movementSpeed * Time.deltaTime);
    }
}