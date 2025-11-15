using UnityEngine;

public class WeaponRotation : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D _rb2d;
    [SerializeField]
    private float _speed = 200;  // Rotation speed in degrees per second

    void Awake()
    {
        // Make Rigidbody2D kinematic so it follows parent movement
        if (_rb2d != null)
            _rb2d.bodyType = RigidbodyType2D.Kinematic;
    }

    void Update()
    {
        // Rotate the weapon around Z axis
        transform.Rotate(0f, 0f, _speed * Time.deltaTime);
    }
}
