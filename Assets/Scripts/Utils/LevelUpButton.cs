using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;
public class LevelUpButton : MonoBehaviour
{
    public TMP_Text weaponName;
    public TMP_Text weaponDesc;
    public Image weaponImg;

    private Weapon assignedWeapon;
    public void ActivateButton(Weapon weapon) 
    {
        weaponName.text=weapon.name;
        weaponDesc.text = weapon.stats[weapon.weaponLevel].description;
        weaponImg.sprite = weapon.weaponImage;
        assignedWeapon= weapon;
    }

    public void SelectUpgrade()
    {
        assignedWeapon.LevelUp();
        AudioManager.Instance.playSound(AudioManager.Instance.upgradeButton);
        UIController.instance.LevelUpPanelClose(); 
        
    }
}
