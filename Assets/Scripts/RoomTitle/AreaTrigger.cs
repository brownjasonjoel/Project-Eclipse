using UnityEngine;

public class AreaTrigger : MonoBehaviour
{
    [SerializeField] private string areaName;

    private bool hasTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered)
            return;

        if (other.CompareTag("Player"))
        {
            hasTriggered = true;

            AreaTitleUI.Instance.ShowArea(areaName);
        }
    }
}