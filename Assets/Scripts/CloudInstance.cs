using UnityEngine;

public class CloudInstance : MonoBehaviour
{
    [SerializeField] private float _initialSpeed;

    void Update()
    {
        transform.position += Vector3.right * _initialSpeed * Time.deltaTime * TimeTravelManager.TimeScale;    
    }
}
