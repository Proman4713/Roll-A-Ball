using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour {
	public float speed = 0;

	private int collectedItems = 0;
	private int totalItems;
	public TextMeshProUGUI countText;
	public GameObject winTextObj;

	private Rigidbody rb;
	private Vector2 movement;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start() {
		rb = GetComponent<Rigidbody>();
		totalItems = GameObject.FindGameObjectsWithTag("PickUp").Length;
		winTextObj.SetActive(false); // I never understood why this was necessary, why not disable it *in* the editor and enable it here when needed?
		SetCountText();
	}

	// Triggered by Player Input component
	void OnMove(InputValue movementVal) {
		movement = movementVal.Get<Vector2>();
	}

	void SetCountText() {
		countText.text = $"Count: {collectedItems}";
		if (collectedItems >= totalItems) {
			winTextObj.SetActive(true);
			Destroy(GameObject.FindWithTag("Enemy"));
		}
	}

	private void FixedUpdate() {
		rb.AddForce(new Vector3(movement.x, 0, movement.y) * speed);
	}

	private void OnTriggerEnter(Collider other) {
		if (other.gameObject.CompareTag("PickUp")) {
			Destroy(other.gameObject);
			collectedItems++;
			SetCountText();
		}
	}

	private void OnCollisionEnter(Collision collision) {
		if (collision.gameObject.CompareTag("Enemy")) {
			Destroy(gameObject);
			winTextObj.GetComponent<TextMeshProUGUI>().text = "You Lose!";
			winTextObj.SetActive(true);
		}
	}
}
