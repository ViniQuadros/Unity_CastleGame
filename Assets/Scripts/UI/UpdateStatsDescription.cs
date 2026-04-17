using TMPro;
using UnityEngine;

public class UpdateStatsDescription : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI statsTitle;
    [SerializeField] private TextMeshProUGUI statsDescription;

    public void UpdateDescription(string title, string description)
    {
        statsTitle.text = title;
        statsDescription.text = description;
    }
}
