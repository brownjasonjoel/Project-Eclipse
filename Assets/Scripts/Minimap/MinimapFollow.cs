using UnityEngine;

public class MinimapFollow : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float height = 50f;

    private void LateUpdate()
    {
        transform.position = new Vector3(
            player.position.x,
            height,
            player.position.z);

        transform.rotation = Quaternion.Euler(
            90f,
            player.eulerAngles.y,
            0f);
    }
}