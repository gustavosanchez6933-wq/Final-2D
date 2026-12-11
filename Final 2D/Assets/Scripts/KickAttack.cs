using System.Threading;
using UnityEngine;

public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime = 1.0f;
    [SerializeField] private Vector3 _kickAmount = Vector3.up;

    private float _timeRemaining;
    // Add a member variable to represent the timer.

    // ------------------------------------------------------------------------
    private void OnEnable()
    {
        _timeRemaining = _lifetime;
    }

    private void Update()
    {
        _timeRemaining -= Time.deltaTime;

        if (_timeRemaining <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Kickable kickable = collision.GetComponentInParent<Kickable>();

        if (kickable != null)
        {
            kickable.Kick(_kickAmount);
        }
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method that runs every frame...
    // Disable this GameObject when time runs out

    // ------------------------------------------------------------------------
    // Use a built-in Unity collision detection method...
    // Check if the colliding object has a Kickable component-
    //      if so, Kick it!
}