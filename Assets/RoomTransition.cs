using UnityEngine;

public class RoomTransition : MonoBehaviour
{
    public Vector2Int direction;
    public bool doWind = false;
    private void OnTriggerEnter2D(Collider2D other)
    {
        CameraManager.Instance.MoveToRoom(direction);
        Debug.Log("Room transition triggered: " + direction);
        if (doWind)
        {
            WindManager.SetWind((int)Mathf.Sign(direction.x) * (CameraManager.Instance.playerRef.presentTiles.activeSelf ? 1 : -1), true);
        }
        else
        {
            WindManager.SetWind((int)Mathf.Sign(direction.x) * (CameraManager.Instance.playerRef.presentTiles.activeSelf ? 1 : -1), false);
        }
    }
}