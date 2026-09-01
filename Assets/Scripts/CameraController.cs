using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform playerTransform;
    private Vector3 offset;

	private void Start() {
        offset = transform.position - playerTransform.position;
	}

	void LateUpdate()
    {
        transform.position = playerTransform.position + offset;
    }
}
