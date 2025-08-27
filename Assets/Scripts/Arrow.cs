using UnityEngine;
public class Arrow: MonoBehaviour {
    public Vector2 velocity = new Vector2(0.0f, 0.0f);
    public GameObject player;
    public float timeoutDuration = 0.01f;
    private float timer = 0f;
    private void Start() {
        timer = 0f;
    }
    private void Update() {
        timer += Time.deltaTime;
        if (timer >= timeoutDuration) {
            Destroy(gameObject);
        }
        Vector2 currentPosition = new Vector2(transform.position.x, transform.position.y);
        Vector2 newPosition = currentPosition + velocity * Time.deltaTime;
        Debug.DrawLine(currentPosition, newPosition, Color.red);
        RaycastHit2D[] hits = Physics2D.LinecastAll(currentPosition, newPosition);
        foreach (RaycastHit2D hit in hits) {
            GameObject other = hit.collider.gameObject;
            if (other != player) {
                if (other.CompareTag("Monster")) {
                    Destroy(other);
                    Destroy(gameObject);
                    break;
                }
            }
        }
        transform.position = newPosition;
    }
}