using UnityEngine;

public class cloudcontrol : MonoBehaviour
{
    [SerializeField]
    private float _speed = 1f;
    [SerializeField]
    private Transform[] _clouds = new Transform[6];
    [SerializeField]
    private float _xLimit = 17f;

    void Update()
    {
        for (int i = 0; i < _clouds.Length; i++)
        {
            _clouds[i].position += Vector3.right * _speed * Time.deltaTime;

            if (_clouds[i].position.x > _xLimit)
            {
                _clouds[i].position -= new Vector3(2 * _xLimit, 0, 0);
            }
        }
    }
}
