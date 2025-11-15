using UnityEngine;
using UnityEngine.SceneManagement;

public class bauenemy : MonoBehaviour
{
    [SerializeField] private float _speed = 1f;
    [SerializeField] private GameObject _crabDead;

    private Rigidbody2D _rb2d;
    private Transform _playerTransform;
    public bool Stopped = false;

    void Start()
    {
        _rb2d = GetComponent<Rigidbody2D>();

        Player player = Player.FindFirstObjectByType<Player>();
        if (player != null)
        {
            _playerTransform = player.transform;
        }
        else
        {
            Stopped = true;
        }
    }

    void Update()
    {
        MoveToPlayer();
    }

    private void MoveToPlayer()
    {
        if (Stopped || _playerTransform == null)
        {
            _rb2d.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 directionToPlayer = _playerTransform.position - transform.position;
        _rb2d.linearVelocity = directionToPlayer.normalized * _speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Weapon"))
        {
            Instantiate(_crabDead, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
        else if (collision.CompareTag("Player"))
        {
            // Make sure GameOverScene exists in Build Settings
            SceneManager.LoadScene("GameOverScene");
            // Do NOT use Time.timeScale = 0 if loading a new scene
        }
    }
}
