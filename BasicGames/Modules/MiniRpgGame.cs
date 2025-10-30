using BasicGames.Utils;

namespace BasicGames.Modules
{
    static class MiniRpgGame
    {
        public static void Play()
        {
            int level = 1;
            int exp = 0;
            int maxHp = 20;
            int playerHp = maxHp;
            int playerAttack = 5;
            int gold = 0;
            int potionCount = 1; // HP potion
            Random rnd = new Random();
            string weapon = "Basic Sword";
            string armor = "Leather Armor";

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Mini RPG Adventure ===\n");
                Console.WriteLine($"Level: {level} | HP: {playerHp}/{maxHp} | Attack: {playerAttack} | Gold: {gold} | Potion: {potionCount}");
                Console.WriteLine($"Weapon: {weapon}, Armor: {armor}\n");
                Console.WriteLine("1. Explore");
                Console.WriteLine("2. Rest");
                Console.WriteLine("3. Status");
                Console.Write("> ");

                string? choice = GameUtils.ReadChoice();
                if (choice == null)
                {
                    if (GameUtils.ConfirmExit()) return;
                    else continue;
                }
                if (choice == "")
                {
                    Console.Clear();
                    Console.WriteLine("[!] Please select a number from the list.");
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                    continue;
                }

                switch (choice)
                {
                    case "1":
                        int eventRoll = rnd.Next(100); // 0–99 for percentages
                        if (eventRoll < 50) // 50% chance: Monster
                        {
                            bool exit = MonsterFight(ref playerHp, playerAttack, ref gold, ref potionCount, ref level, ref exp, ref maxHp, rnd);
                            if (exit) return;
                        }
                        else if (eventRoll < 60) // 10% chance: Merchant
                        {
                            bool exit = HandleMerchant(ref gold, ref potionCount, ref weapon, ref armor);
                            if (exit) return;
                        }
                        else if (eventRoll < 85) // 25% chance: Found Gold
                        {
                            Console.Clear();
                            int foundGold = rnd.Next(5, 11);
                            gold += foundGold;
                            Console.WriteLine($"You found {foundGold} gold in a chest!");
                            Console.WriteLine("\nPress Enter to continue...");
                            Console.ReadLine();
                        }
                        else // 15% chance: Nothing happens
                        {
                            Console.Clear();
                            Console.WriteLine("The forest is quiet... nothing happens.");
                            Console.WriteLine("\nPress Enter to continue...");
                            Console.ReadLine();
                        }
                        break;

                    case "2":
                        Console.Clear();
                        Console.WriteLine("You take a rest and recover 5 HP.");
                        playerHp = Math.Min(playerHp + 5, maxHp);
                        Console.WriteLine("\nPress Enter to continue...");
                        Console.ReadLine();
                        break;

                    case "3":
                        Console.Clear();
                        Console.WriteLine("=== Status ===");
                        Console.WriteLine($"Level: {level}");
                        Console.WriteLine($"HP: {playerHp}/{maxHp}");
                        Console.WriteLine($"Attack: {playerAttack}");
                        Console.WriteLine($"Gold: {gold}");
                        Console.WriteLine($"Potion: {potionCount}");
                        Console.WriteLine($"Weapon: {weapon}");
                        Console.WriteLine($"Armor: {armor}");
                        Console.WriteLine($"EXP: {exp}/{level * 10}");
                        Console.WriteLine("\nPress Enter to continue...");
                        Console.ReadLine();
                        break;

                    default:
                        Console.Clear();
                        Console.WriteLine("[!] Invalid choice. Enter a number from the list.");
                        Console.WriteLine("\nPress Enter to continue...");
                        Console.ReadLine();
                        break;
                }

                // Win condition
                if (level >= 5 && exp >= level * 10)
                {
                    Console.Clear();
                    Console.WriteLine("🎉 You reached the max level and defeated the Evil Dragon!");
                    Console.WriteLine("You Win!");
                    break;
                }

                if (playerHp <= 0)
                {
                    Console.Clear();
                    Console.WriteLine("💀 You were defeated in battle...");
                    break;
                }
            }

            int finalScore = gold * 10 + exp * 5;
            Console.WriteLine($"\nYour final score: {finalScore}");
            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }

        // --------------------------
        static bool MonsterFight(
            ref int playerHp,
            int playerAttack,
            ref int gold,
            ref int potionCount,
            ref int level,
            ref int exp,
            ref int maxHp,
            Random rnd)
        {
            (string name, int hp, int attack, int minGold, int maxGold, int expReward)[] monsters = {
                ("Wolf", 8, 2, 3, 6, 3),
                ("Goblin", 12, 3, 5, 10, 5),
                ("Troll", 20, 5, 8, 15, 8),
                ("Dragon", 35, 8, 20, 40, 15)
            };

            int monsterIndex;
            if (level == 1) monsterIndex = rnd.Next(0, 2);
            else if (level == 2) monsterIndex = rnd.Next(0, 3);
            else monsterIndex = rnd.Next(monsters.Length);

            var monster = monsters[monsterIndex];
            int monsterHp = monster.hp;
            int monsterAttack = monster.attack;
            string monsterName = monster.name;

            while (playerHp > 0 && monsterHp > 0)
            {
                Console.Clear();
                Console.WriteLine($"=== Battle: {monsterName} ===");
                Console.WriteLine($"Your HP: {playerHp}/{maxHp} | {monsterName} HP: {monsterHp}\n");
                Console.WriteLine("1. Attack");
                Console.WriteLine("2. Use HP Potion");
                Console.WriteLine("3. Run");
                Console.Write("> ");

                string? choice = GameUtils.ReadChoice();
                if (choice == null)
                {
                    if (GameUtils.ConfirmExit()) return true;
                    else continue;
                }
                if (choice == "")
                {
                    Console.Clear();
                    Console.WriteLine("[!] Please select a number from the list (1–3).");
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                    continue;
                }

                switch (choice)
                {
                    case "1":
                        int dmg = playerAttack + rnd.Next(0, 3);
                        monsterHp -= dmg;
                        Console.Clear();
                        Console.WriteLine($"You hit {monsterName} for {dmg} damage!");
                        break;

                    case "2":
                        if (potionCount > 0)
                        {
                            int heal = 10;
                            playerHp = Math.Min(playerHp + heal, maxHp);
                            potionCount--;
                            Console.Clear();
                            Console.WriteLine($"You used a HP Potion and restored {heal} HP!");
                        }
                        else Console.WriteLine("[!] No HP potions left!");
                        break;

                    case "3":
                        Console.Clear();
                        Console.WriteLine($"You ran away from {monsterName}!");
                        Console.WriteLine("\nPress Enter to continue...");
                        Console.ReadLine();
                        return false;

                    default:
                        Console.Clear();
                        Console.WriteLine("[!] Invalid choice. Enter 1–3.");
                        Console.WriteLine("\nPress Enter to continue...");
                        Console.ReadLine();
                        continue;
                }

                if (monsterHp > 0 && choice != "2")
                {
                    int enemyDmg = monsterAttack + rnd.Next(0, 2);
                    playerHp -= enemyDmg;
                    if (playerHp < 0) playerHp = 0;
                    Console.WriteLine($"{monsterName} hits you for {enemyDmg} damage!");
                }

                if (playerHp <= 0) break;

                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }

            if (monsterHp <= 0)
            {
                int loot = rnd.Next(monster.minGold, monster.maxGold + 1);
                gold += loot;
                exp += monster.expReward;
                Console.Clear();
                Console.WriteLine($"You defeated {monsterName} and gained {loot} gold + {monster.expReward} EXP!");

                while (exp >= level * 10 && level < 5)
                {
                    exp -= level * 10;
                    level++;
                    maxHp += 10;
                    playerAttack += 2;
                    playerHp = maxHp;
                    Console.WriteLine($"🎉 Level Up! You are now Level {level}. HP & Attack increased.");
                }

                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }

            return false;
        }

        // --------------------------
        static bool HandleMerchant(ref int gold, ref int potionCount, ref string weapon, ref string armor)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Merchant ===\n");
                Console.WriteLine($"Gold: {gold}");
                Console.WriteLine("1. Buy HP Potion (5 gold)");
                Console.WriteLine("2. Buy Weapon Upgrade (10 gold)");
                Console.WriteLine("3. Buy Armor Upgrade (10 gold)");
                Console.WriteLine("0. Leave Merchant");
                Console.Write("> ");

                string? choice = GameUtils.ReadChoice();
                if (choice == null)
                {
                    if (GameUtils.ConfirmExit()) return true;
                    else continue;
                }
                if (choice == "")
                {
                    Console.Clear();
                    Console.WriteLine("[!] Please select a number from the list (0–3).");
                    Console.WriteLine("\nPress Enter to continue...");
                    Console.ReadLine();
                    continue;
                }

                switch (choice)
                {
                    case "1":
                        if (gold >= 5)
                        {
                            gold -= 5;
                            potionCount++;
                            Console.WriteLine("You bought 1 HP Potion!");
                        }
                        else Console.WriteLine("[!] Not enough gold!");
                        break;

                    case "2":
                        if (gold >= 10)
                        {
                            gold -= 10;
                            weapon = "Upgraded Sword";
                            Console.WriteLine("You upgraded your weapon!");
                        }
                        else Console.WriteLine("[!] Not enough gold!");
                        break;

                    case "3":
                        if (gold >= 10)
                        {
                            gold -= 10;
                            armor = "Upgraded Armor";
                            Console.WriteLine("You upgraded your armor!");
                        }
                        else Console.WriteLine("[!] Not enough gold!");
                        break;

                    case "0":
                        return false;

                    default:
                        Console.Clear();
                        Console.WriteLine("[!] Invalid choice. Enter 0–3.");
                        break;
                }

                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }
        }
    }
}
