using Unity.VisualScripting;
using UnityEngine;

public class BoxesAreStupid : MonoBehaviour
{
    [SerializeField] Transform playerCollider;
    [SerializeField] Transform box;

    // Boxes need to:
    // a) be breakable
    // b) be rigidbodys (so that when boxes underneath are broken, the fall)
    // c) block player collision, and
    // d) not be movable by players
    // there seems to be no way to have a collider on the box that makes it both
    // block the player's movement but also isnt moved by the player - even increasing
    // the box mass extremely high does not change how much it is moved by player collisions,
    // and this seems to be out of our control since we're using the CharacterController component.
    // And so this solution: have two colliders, one on the rigid body that only interacts with the
    // environment, and on the `playerCollider` object (which does _not_ have a RB) that prevents player movement.
    // These colliders need to be kept in sync with each other, and that's what this script does.
    void LateUpdate()
    {
        if (box.IsDestroyed())
        {
            Destroy(gameObject);
            return;
        }
        if (!box.GetComponent<Breakable>().GetIsBroken())
        {
            playerCollider.transform.SetLocalPositionAndRotation(box.localPosition, box.localRotation);
            return;
        }
        else if (!playerCollider.IsDestroyed())
        {
            Destroy(playerCollider.gameObject);
        }
    }
}
