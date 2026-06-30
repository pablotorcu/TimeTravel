using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] private TimeTravelManager _timeTravelManager;
    [SerializeField] private Volume _timeTravelVolume;
    private SpriteRenderer _sRenderer;
    private Animator _animator;
    private Rigidbody2D _rb;
    private Vector2 _movement;
    private float _currentTime;
    private bool _recording;
    private bool _timeTravel;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _sRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (_timeTravel) { return; }

        _movement.x = Input.GetAxisRaw("Horizontal");
        _movement.y = Input.GetAxisRaw("Vertical");
        _movement = _movement.normalized;
        if(_movement.x > 0)
        {
            _sRenderer.flipX = false;
        }
        else if(_movement.x < 0)
        {
            _sRenderer.flipX = true;
        }
        _animator.SetBool("Moving", _movement.magnitude > 0);

        if (_movement.magnitude > 0 && !_recording) 
        {
            _recording = true;
        }
        if(_recording)
        {
            _currentTime += Time.deltaTime;
            if (_movement.magnitude > 0) 
            {
                _timeTravelManager.AddTravelData(new TimeTravelData(transform.position, _sRenderer.flipX, _currentTime));
            }
        }

        if (_recording && Input.GetKeyDown(KeyCode.Return))
        {
            if (_timeTravelManager.GetTravelData().Count > 60)
            {
                _rb.linearVelocity = Vector2.zero;
                _timeTravel = true;
                StartCoroutine(CrTravelInTime());
            }
        }
    }

    void FixedUpdate()
    {
        _rb.linearVelocity = _movement * moveSpeed;
    }

    IEnumerator CrTravelInTime()
    {
        TimeTravelManager.TimeScale = -1f;
        float timeTravelSpeed = 4f;
        _timeTravelVolume.weight = 1;
        List<TimeTravelData> tData = _timeTravelManager.GetTravelData();
        yield return null;
        for (int i = tData.Count - 1; i >= 0; i--) 
        {
            transform.position = tData[i].position;
            _sRenderer.flipX = tData[i].flipped;
            if (i > 0)
            {
                float waitTime = tData[i].moment - tData[i - 1].moment;
                //Aqui uso el animator para simular pero otra opción es guardar el sprite del personaje en el TimeTravelData
                _animator.SetBool("Moving", waitTime < 0.1f);
                _animator.SetFloat("Speed", timeTravelSpeed);
                waitTime /= timeTravelSpeed;
                yield return new WaitForSeconds(waitTime);
            }
        }
        _animator.SetFloat("Speed", 1f);
        _timeTravelVolume.weight = 0;
        _timeTravel = false;
        _timeTravelManager.ResetTravelData();
        TimeTravelManager.TimeScale = 1f;
    }
}