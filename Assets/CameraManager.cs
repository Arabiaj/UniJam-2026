using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance;

    public player playerRef;

    public float roomWidth = 26f;
    public float roomHeight = 9f;

    public float moveSpeed = 8f;

    private Vector2Int currentRoom = new Vector2Int(0, 1);
    public Vector2Int CurrentRoom { get { return currentRoom; } }
    private Vector3 targetPosition;

    public bool IsMoving { get; private set; }

    private void Awake()
    {
        Instance = this;

        targetPosition = transform.position;
        playerRef.SetCurrentRoom(currentRoom);
    }

    private void Update()
    {
        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        IsMoving = Vector3.Distance(transform.position, targetPosition) > 0.01f;

        if (!IsMoving)
        {
            transform.position = targetPosition;
        }
    }

    public void Move(Vector2Int direction)
    {
        if (IsMoving) return;

        currentRoom += direction;

        targetPosition = new Vector3(
            currentRoom.x * roomWidth,
            currentRoom.y * roomHeight,
            transform.position.z
        );

        playerRef.SetCurrentRoom(currentRoom);
    }
    public void MoveToRoom(Vector2Int room)
    {
        if (IsMoving)
            return;

        currentRoom = room;

        targetPosition = new Vector3(
            room.x * roomWidth,
            room.y * roomHeight,
            transform.position.z
        );

        playerRef.SetCurrentRoom(currentRoom);
    }
}