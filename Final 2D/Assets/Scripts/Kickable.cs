using UnityEngine;
using static Kickable;

// Add an enum to represent an item's rarity.

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private GameObject _explosionVfxPrefab;

    [SerializeField] private Itemrarity _rarity;

    public enum Itemrarity
    {
        _commonPoints,
        _uncommonPoints,
        _rarePoints
    }
    // Add a member variable to represent this item's rarity.


    private bool _wasKicked;
    private GameController _gameController;

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void Start ()
    {
        _gameController = GameObject.FindFirstObjectByType<GameController>();
    }

    // ------------------------------------------------------------------------
    public void Kick(Vector3 force)
    {
        _rigidbody.AddForce(force, ForceMode2D.Impulse);

        if (!_wasKicked)
        {
            _wasKicked = true;
            _gameController.Kicked(gameObject, _rarity);
        }
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_wasKicked)
            Explode();
    }

    // ------------------------------------------------------------------------
    private void Explode()
    {
        Instantiate(_explosionVfxPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
        // Create the explosion VFX.

        // Destroy this item.
    }
}
