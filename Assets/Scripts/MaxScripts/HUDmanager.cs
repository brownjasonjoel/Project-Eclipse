using UnityEngine;
using TMPro;

public class HUDmanager : MonoBehaviour
{
    public Health health;
    public weaponManager weaponManager;
    public pistol pistol;
    public playerInventory playerInventory;

    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text armorText;
    [SerializeField] private TMP_Text ammoText;
    [SerializeField] private TMP_Text activeWeaponText;
    [SerializeField] private TMP_Text keyText;

    private void Update()
    {
        UpdateHealthHUD();
        UpdateActveWeaponHUD();
        UpdateAmmoHUD();
        UpdateKeyCount();
    }

    private void UpdateHealthHUD()
    {
        healthText.text = $"{health.CurrentHealth} / {health.maxHealth}";
        armorText.text = $"{health.CurrentArmor} / {health.maxArmor}";
    }

    private void UpdateActveWeaponHUD()
    {
        switch (weaponManager.ActiveWeapon)
        {
            case 1:
                activeWeaponText.text = "Knife";
                ammoText.gameObject.SetActive(false);
                break;
            case 2:
                activeWeaponText.text = "Pistol";
                ammoText.gameObject.SetActive(true);
                break;
        }

    }

    private void UpdateAmmoHUD()
    {
        ammoText.text = $"{pistol.CurrentAmmo} / {pistol.CurrentRAmmo}";
    }

    private void UpdateKeyCount()
    {
        if (playerInventory.KeyCount == 0)
        {
            keyText.text = "";
        }
        else if (playerInventory.KeyCount != 0)
        {
            keyText.text = $"Keys: {playerInventory.KeyCount}";
        }
    }

}
