using UnityEngine;

public class GroundedGizmo : MonoBehaviour
{
    [SerializeField] private GameObject sphere;
    [SerializeField] private Material groundedMaterial;
    [SerializeField] private Material notGroundedMaterial;

    void Update()
    {
        if (sphere && sphere.activeSelf && GameManager.Instance != null)
        {
            PlayerMovementController playerMovement = GameManager.Instance.GetPlayerMovementController();
            if (playerMovement != null)
            {
                bool grounded = playerMovement.isGrounded;
                sphere.GetComponent<Renderer>().material = grounded ? groundedMaterial : notGroundedMaterial;
            }
        }
    }
}
