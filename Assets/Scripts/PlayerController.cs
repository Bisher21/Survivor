using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;
    [SerializeField]
    private Rigidbody2D rb;
    [SerializeField]
    private Animator anim;
    [SerializeField]
    private float moveSpeed;
    public float maxHealth;
    public float currentHealth;
    public int experience;
    [SerializeField]
    private float immunityDuration;
    [SerializeField]
    private float immunityTimer;
    [SerializeField]
    private Weapon activeWeapon;


    public Vector3 playerMoveDirection;
    private bool isImmune;



    public int currentLevel;
    public int maxLevels;
    public List<int> playerLevels;



    private void Awake()
    {
        if(instance !=null && instance != this)
        {
            Destroy(this);
        }
        else
        {
            instance = this;
        }
            
    }

    private void Start()
    {
        for(int i = playerLevels.Count; i < maxLevels; i++)
        {
            playerLevels.Add(Mathf.CeilToInt(playerLevels[playerLevels.Count - 1]*1.1f)+15);
        }
        currentHealth = maxHealth;
        UIController.instance.UpdateHealthSlider();
        UIController.instance.UpdateExperienceSlider();
    }


    void Update()
    {
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");
        playerMoveDirection = new Vector2(inputX , inputY ).normalized;
        anim.SetFloat("moveX", inputX);
        anim.SetFloat("moveY", inputY);

        if (playerMoveDirection==Vector3.zero)
        {
            anim.SetBool("moving", false);
        }
        else
        {
            anim.SetBool("moving", true);
        }
        if (immunityTimer > 0)
        {
            immunityTimer-=Time.deltaTime;
        }
        else
        {
            isImmune = false;
        }
        
    }
    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            playerMoveDirection.x * moveSpeed,
            playerMoveDirection.y * moveSpeed );
    }


    public void TakeDamage(float damage)
    {
        if (!isImmune)
        {
            isImmune = true;
            immunityTimer = immunityDuration;
            currentHealth -= damage;
            UIController.instance.UpdateHealthSlider();
            if (currentHealth <= 0)
            {
                gameObject.SetActive(false);

                GameManager.instance.GameOver();
            }
        }
        

    }

    public void GetExperience(int experienceToGet)
    {
        experience += experienceToGet;
        UIController.instance.UpdateExperienceSlider();
        if(experience>= playerLevels[currentLevel - 1])
        {
            LevelUp();
        }
    }
    public void LevelUp()
    {
        experience -= playerLevels[currentLevel - 1];
        currentLevel++;
        UIController.instance.UpdateExperienceSlider();
        UIController.instance.levelUpButtons[0].ActivateButton(activeWeapon);
       UIController.instance.LevelUpPanelOpen();
    }
}
