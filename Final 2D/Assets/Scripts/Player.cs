using System.Collections.Generic;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;

    [SerializeField] private Collider2D _collider;

    [SerializeField] private float _speed;
    [SerializeField] private float _jump;

    [SerializeField] private float _attackCooldown;

    private bool _facingLeft;
    private bool _isGrounded = true;

    private float _attackTime;

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
    // Detect input to move player left/right, jump, and kick
    // Change character facing with SpriteRenderer.flipX value
    // Set animation parameters 

    // ------------------------------------------------------------------------
    private void Update()
    {
        _rigidbody.linearVelocity = new Vector2(
            Input.GetAxis("Horizontal") * _speed,
            _rigidbody.linearVelocity.y
            );

        if ((Input.GetKey(KeyCode.W) ||
             Input.GetKeyDown(KeyCode.UpArrow)) && _isGrounded)
        {
            _isGrounded = false;

            _rigidbody.linearVelocity = new Vector2(
                _rigidbody.linearVelocity.x,
                _jump
            
            );
        }
        _attackTime -= Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.Space) && _attackTime <= 0.0f)
        {
            Kick();
        }

        // Change character facing 
        if (Input.GetAxis("Horizontal") < 0 && !_facingLeft)
        {
            _spriteRenderer.flipX = true;
            _facingLeft = true;
        }
        else if (Input.GetAxis("Horizontal") > 0 && _facingLeft)
        {
            _spriteRenderer.flipX = false;
            _facingLeft = false;
        }
        _animator.SetBool("walk", _rigidbody.linearVelocity.x != 0.0f);
        _animator.SetBool("jump", !_isGrounded);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        string tag = collision.gameObject.tag;
        if (tag.Equals("Ground") || tag.Equals("Platform"))
        {
            _isGrounded = true;
        }
    }



    private void Kick()
    {
        {
            _attackTime = _attackCooldown;
            _animator.SetTrigger("kick");

            if (_facingLeft)
            {
                _kickLeft.SetActive(true);
            }
            else
            {
                _kickRight.SetActive(true);
            }
        }
        // Set animation parameter.

        // Either activate left or right kick based on character facing
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.
}

