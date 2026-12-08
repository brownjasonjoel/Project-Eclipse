using TMPro;
using UnityEngine;
using System.Collections;

public class AreaTitleUI : MonoBehaviour
{
    public static AreaTitleUI Instance;

    [SerializeField] private TMP_Text areaText;
    [SerializeField] private float displayTime = 3f;

    private Coroutine currentRoutine;

    private void Awake()
    {
        Instance = this;
        areaText.text = "";
    }

    public void ShowArea(string areaName)
    {
        if (currentRoutine != null)
        {
            StopCoroutine(currentRoutine);
        }

        currentRoutine =
            StartCoroutine(
                ShowAreaRoutine(areaName));
    }

    private IEnumerator ShowAreaRoutine(string areaName)
    {
        areaText.text = areaName;

        yield return new WaitForSeconds(displayTime);

        areaText.text = "";
    }
}