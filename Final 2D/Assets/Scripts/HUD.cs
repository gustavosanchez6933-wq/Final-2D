using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;

    [SerializeField] private TMP_Text _timerText;

    [SerializeField] private TMP_Text _commonPointsText;
    [SerializeField] private TMP_Text _uncommonPointsText;
    [SerializeField] private TMP_Text _rarePointsText;
    // Add member variables for all of the Text you'll need to update.

    private List<ChecklistItemUI> _checklistItems = new List<ChecklistItemUI>();


    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {
        foreach (GameObject item in items)
        {
            ChecklistItemUI newItem = Instantiate(_checklistItemPrefab, _checklistParent);
            newItem.SetItem(item);
            _checklistItems.Add(newItem);
        }
        // For every entry in 'items',
        //      create a new ChecklistItemUI GameObject.
        // Set its parent to _checklistParent.
        // Use the correct method in ChecklistItemUI to setup its required item.

    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        foreach (ChecklistItemUI checklistItem in _checklistItems)
        {
            if (checklistItem._requiredItem == item)
            {
                checklistItem.FoundItem();
            }
        }
    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        _commonPointsText.text = "Common:" + commonPoints.ToString();
        _uncommonPointsText.text = "Uncommon:" + uncommonPoints.ToString();
        _rarePointsText.text = "Rare:" + rarePoints.ToString();


    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText(float timeLeft)
    {
        _timerText.text = timeLeft.ToString();
    }
}