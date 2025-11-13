using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Character Info")]
    public string playerName = "DragonSlayer";
    public int level = 1;
    public string characterClass = "Warrior";
    public string guildName = "Night Watch"; // новый string
    public bool isVIP = false;               // новый bool

    [Header("Combat Stats")]
    public int health = 100;
    public int maxHealth = 100;
    public int mana = 50;
    public int attack = 25;
    public int defense = 15;
    public float critChance = 0.15f;         // новый float
    public bool hasShield = true;            // новый bool

    [Header("Game Progress")]
    public int experience = 0;
    public int gold = 150;
    public float playtimeHours = 2.5f;
    public bool hasCompletedTutorial = true;
    public string currentQuest = "Slay the Dragon"; // новый string
    public int enemiesDefeated = 12;                // новый int

    [Header("Inventory")]
    public int healthPotions = 3;
    public int keys = 1;
    public string currentWeapon = "Iron Sword";
    public float weight = 12.5f;         // новый float
    public bool hasMagicRing = false;    // новый bool

    void Start()
    {
        DisplayCharacterSheet();
    }

    void Update()
    {
        // LEVEL UP
        if (Input.GetKeyDown(KeyCode.L))
        {
            level++;
            maxHealth += 20;
            health = maxHealth;
            attack += 5;
            defense += 3;
            mana += 10;

            Debug.Log("LEVEL UP! Now level " + level);
            Debug.Log("Stats increased!");
        }

        // USE HEALTH POTION
        if (Input.GetKeyDown(KeyCode.H))
        {
            if (healthPotions > 0 && health < maxHealth)
            {
                healthPotions--;
                health += 30;
                if (health > maxHealth) health = maxHealth;

                Debug.Log("Used health potion! Health: " + health + "/" + maxHealth);
                Debug.Log("Potions remaining: " + healthPotions);
            }
            else if (healthPotions <= 0)
            {
                Debug.Log("No health potions left!");
            }
            else
            {
                Debug.Log("Health is already full!");
            }
        }

        // DISPLAY CHARACTER SHEET
        if (Input.GetKeyDown(KeyCode.I))
        {
            DisplayCharacterSheet();
        }

        // RESET STATS (R)
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetStats();
        }
    }

    void DisplayCharacterSheet()
    {
        Debug.Log("=== CHARACTER SHEET ===");
        Debug.Log("Name: " + playerName + " the " + characterClass);
        Debug.Log("Guild: " + guildName + " | VIP: " + isVIP);
        Debug.Log("Level: " + level);
        Debug.Log("Health: " + health + "/" + maxHealth);
        Debug.Log("Mana: " + mana);
        Debug.Log("Attack: " + attack + " | Defense: " + defense);
        Debug.Log("Crit Chance: " + (critChance * 100) + "% | Shield: " + hasShield);
        Debug.Log("Experience: " + experience + " XP | Enemies Defeated: " + enemiesDefeated);
        Debug.Log("Gold: " + gold + " coins | Quest: " + currentQuest);
        Debug.Log("Playtime: " + playtimeHours + " hours");
        Debug.Log("Current Weapon: " + currentWeapon);
        Debug.Log("Weight: " + weight + " | Magic Ring: " + hasMagicRing);
        Debug.Log("Items: " + healthPotions + " potions, " + keys + " keys");
        Debug.Log("Tutorial Complete: " + hasCompletedTutorial);
        Debug.Log("========================");
    }

    void ResetStats()
    {
        playerName = "Noob";
        level = 0;
        characterClass = "";
        guildName = "";
        isVIP = false;

        health = 0;
        maxHealth = 0;
        mana = 0;
        attack = 0;
        defense = 0;
        critChance = 0;
        hasShield = false;

        experience = 0;
        gold = 0;
        playtimeHours = 0;
        hasCompletedTutorial = false;
        currentQuest = "";
        enemiesDefeated = 0;

        healthPotions = 0;
        keys = 0;
        currentWeapon = "";
        weight = 0;
        hasMagicRing = false;

        Debug.Log("STATS RESET! Character renamed to 'Noob'.");
    }
}
