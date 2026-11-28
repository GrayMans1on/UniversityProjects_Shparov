using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.ExceptionServices;
using CharacterRPG;
using NUnit.Framework;

namespace CharacterRPG.Tests
{
    [TestFixture]
    public class Tests
    {
        private static Character CreateCharacter(int gold = 50, int level = 1, int experience = 0)
        {
            return new Character("Aria", "Mage", 100, level, experience, gold, 12, 5, new List<string>());
        }

        [Test]
        public void Constructor_SetsAllCharacteristics()
        {
            Character character = CreateCharacter();

            Assert.Multiple(() =>
            {
                Assert.That(character.Name, Is.EqualTo("Aria"));
                Assert.That(character.CharacterClass, Is.EqualTo("Mage"));
                Assert.That(character.MaxHealth, Is.EqualTo(100));
                Assert.That(character.Health, Is.EqualTo(100));
                Assert.That(character.Level, Is.EqualTo(1));
                Assert.That(character.Experience, Is.Zero);
                Assert.That(character.Gold, Is.EqualTo(50));
                Assert.That(character.Strength, Is.EqualTo(12));
                Assert.That(character.Defence, Is.EqualTo(5));
                Assert.That(character.Inventory, Is.Empty);
            });
        }

        [TestCase((string?)null)]
        [TestCase("")]
        public void Constructor_RejectsEmptyName(string? name)
        {
            Assert.Catch<ArgumentException>(() =>
                new Character(name!, "Mage", 100, 1, 0, 50, 12, 5, new List<string>()));
        }

        [TestCase((string?)null)]
        [TestCase("")]
        public void Constructor_RejectsEmptyClass(string? characterClass)
        {
            Assert.Catch<ArgumentException>(() =>
                new Character("Aria", characterClass!, 100, 1, 0, 50, 12, 5, new List<string>()));
        }

        [TestCase((string?)null)]
        [TestCase("")]
        public void Constructor_RejectsInvalidInventoryItem(string? item)
        {
            Assert.Catch<ArgumentException>(() =>
                new Character("Aria", "Mage", 100, 1, 0, 50, 12, 5, new List<string> { item! }));
        }

        [Test]
        [Category("EdgeCases")]
        public void Constructor_RejectsNullInventory()
        {
            Assert.Catch<ArgumentException>(() =>
                new Character("Aria", "Mage", 100, 1, 0, 50, 12, 5, null!));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Constructor_RejectsInvalidMaxHealth(int maxHealth)
        {
            Assert.Catch<ArgumentException>(() =>
                new Character("Aria", "Mage", maxHealth, 1, 0, 50, 12, 5, new List<string>()));
        }

        [TestCase(0, 5)]
        [TestCase(-1, 5)]
        [TestCase(12, 0)]
        [TestCase(12, -1)]
        public void Constructor_RejectsInvalidCombatStats(int strength, int defence)
        {
            Assert.Catch<ArgumentException>(() =>
                new Character("Aria", "Mage", 100, 1, 0, 50, strength, defence, new List<string>()));
        }

        [Test]
        public void Constructor_AllowsZeroGold()
        {
            Assert.That(CreateCharacter(gold: 0).Gold, Is.Zero);
        }

        [Test]
        public void Constructor_RejectsNegativeGold()
        {
            Assert.Catch<ArgumentException>(() => CreateCharacter(gold: -1));
        }

        [Test]
        public void Constructor_RejectsNegativeExperience()
        {
            Assert.Catch<ArgumentException>(() => CreateCharacter(experience: -1));
        }

        [TestCase(-1)]
        public void Constructor_RejectsInvalidLevel(int level)
        {
            Assert.Catch<ArgumentException>(() => CreateCharacter(level: level));
        }

        [Test]
        public void GetDamage_ReducesHealth()
        {
            Character character = CreateCharacter();
            character.GetDamage(25);
            Assert.That(character.Health, Is.EqualTo(75));
        }

        [TestCase(100)]
        [TestCase(150)]
        public void GetDamage_ThrowsOnDeathAndClampsHealthToZero(int damage)
        {
            Character character = CreateCharacter();

            Assert.Multiple(() =>
            {
                Assert.Throws<Exception>(() => character.GetDamage(damage));
                Assert.That(character.Health, Is.Zero);
            });
        }

        [TestCase(0)]
        [TestCase(-10)]
        public void GetDamage_RejectsInvalidAmount(int amount)
        {
            Character character = CreateCharacter();
            Assert.Catch<ArgumentException>(() => character.GetDamage(amount));
            Assert.That(character.Health, Is.EqualTo(100));
        }

        [Test]
        public void Heal_RestoresHealth()
        {
            Character character = CreateCharacter();
            character.GetDamage(40);
            character.Heal(15);
            Assert.That(character.Health, Is.EqualTo(75));
        }

        [TestCase(100)]
        [TestCase(int.MaxValue, Category = "EdgeCases")]
        public void Heal_DoesNotExceedMaxHealth(int amount)
        {
            Character character = CreateCharacter();
            character.GetDamage(20);
            character.Heal(amount);
            Assert.That(character.Health, Is.EqualTo(character.MaxHealth));
        }

        [TestCase(0)]
        [TestCase(-10)]
        public void Heal_RejectsInvalidAmount(int amount)
        {
            Character character = CreateCharacter();
            character.GetDamage(25);
            Assert.Catch<ArgumentException>(() => character.Heal(amount));
            Assert.That(character.Health, Is.EqualTo(75));
        }

        [Test]
        public void AddExperience_IncreasesExperience()
        {
            Character character = CreateCharacter(experience: 20);
            character.AddExperience(30);
            Assert.That(character.Experience, Is.EqualTo(50));
        }

        [TestCase(0)]
        [TestCase(-10)]
        public void AddExperience_RejectsInvalidAmount(int amount)
        {
            Character character = CreateCharacter(experience: 20);
            Assert.Catch<ArgumentException>(() => character.AddExperience(amount));
            Assert.That(character.Experience, Is.EqualTo(20));
        }

        [Test]
        public void UpgradeLevel_IncreasesLevel()
        {
            Character character = CreateCharacter();
            character.UpgradeLevelByOne();
            character.UpgradeLevel();
            character.UpgradeLevel(3);
            Assert.That(character.Level, Is.EqualTo(6));
        }

        [TestCase(0)]
        [TestCase(-2)]
        public void UpgradeLevel_RejectsInvalidAmount(int amount)
        {
            Character character = CreateCharacter();
            Assert.Catch<ArgumentException>(() => character.UpgradeLevel(amount));
            Assert.That(character.Level, Is.EqualTo(1));
        }

        [Test]
        public void AddGold_IncreasesGold()
        {
            Character character = CreateCharacter();
            character.AddGold(25);
            Assert.That(character.Gold, Is.EqualTo(75));
        }

        [TestCase(0)]
        [TestCase(-10)]
        public void AddGold_RejectsInvalidAmount(int amount)
        {
            Character character = CreateCharacter();
            Assert.Catch<ArgumentException>(() => character.AddGold(amount));
            Assert.That(character.Gold, Is.EqualTo(50));
        }

        [TestCase(20, 30)]
        [TestCase(50, 0)]
        public void TrySpendGold_SpendsAvailableGold(int amount, int expected)
        {
            Character character = CreateCharacter();
            Assert.That(character.TrySpendGold(amount), Is.True);
            Assert.That(character.Gold, Is.EqualTo(expected));
        }

        [Test]
        public void TrySpendGold_RejectsInsufficientGold()
        {
            Character character = CreateCharacter();
            Assert.That(character.TrySpendGold(51), Is.False);
            Assert.That(character.Gold, Is.EqualTo(50));
        }

        [TestCase(0)]
        [TestCase(-10)]
        public void TrySpendGold_RejectsInvalidAmount(int amount)
        {
            Character character = CreateCharacter();
            Assert.Throws<ArgumentException>(() => character.TrySpendGold(amount));
            Assert.That(character.Gold, Is.EqualTo(50));
        }

        [Test]
        [Category("EdgeCases")]
        public void AddExperience_DoesNotOverflow()
        {
            Character character = CreateCharacter(experience: int.MaxValue);
            TryIncreaseAtLimit(() => character.AddExperience(1));
            Assert.That(character.Experience, Is.EqualTo(int.MaxValue));
        }

        [Test]
        [Category("EdgeCases")]
        public void AddGold_DoesNotOverflow()
        {
            Character character = CreateCharacter(gold: int.MaxValue);
            TryIncreaseAtLimit(() => character.AddGold(1));
            Assert.That(character.Gold, Is.EqualTo(int.MaxValue));
        }

        [TestCase(false)]
        [TestCase(true)]
        [Category("EdgeCases")]
        public void UpgradeLevel_DoesNotOverflow(bool byOne)
        {
            Character character = CreateCharacter(level: int.MaxValue);

            if (byOne)
            {
                TryIncreaseAtLimit(() => character.UpgradeLevelByOne());
            }
            else
            {
                TryIncreaseAtLimit(() => character.UpgradeLevel(1));
            }

            Assert.That(character.Level, Is.EqualTo(int.MaxValue));
        }

        [Test]
        public void AddAndRemoveItem_UpdatesInventory()
        {
            Character character = CreateCharacter();
            character.AddItem("Potion");
            character.AddItem("Key");
            Assert.That(character.Inventory, Is.EqualTo(new[] { "Potion", "Key" }));
            character.RemoveItem("Potion");
            Assert.That(character.Inventory, Is.EqualTo(new[] { "Key" }));
        }

        // The assignment requires InvalidOperationException for invalid inventory operations.
        [TestCase((string?)null)]
        [TestCase("")]
        public void AddItem_RejectsInvalidItem(string? item)
        {
            Character character = CreateCharacter();
            Assert.Multiple(() =>
            {
                Assert.Throws<InvalidOperationException>(() => character.AddItem(item!));
                Assert.That(character.Inventory, Is.Empty);
            });
        }

        [Test]
        public void RemoveItem_RejectsMissingItem()
        {
            Character character = CreateCharacter();
            character.AddItem("Key");
            Assert.Throws<InvalidOperationException>(() => character.RemoveItem("Potion"));
            Assert.That(character.Inventory, Is.EqualTo(new[] { "Key" }));
        }

        [TestCase((string?)null)]
        [TestCase("")]
        public void RemoveItem_RejectsInvalidItem(string? item)
        {
            Character character = CreateCharacter();
            character.AddItem("Key");
            Assert.Throws<InvalidOperationException>(() => character.RemoveItem(item!));
            Assert.That(character.Inventory, Is.EqualTo(new[] { "Key" }));
        }

        [Test]
        public void RemoveItem_RemovesOnlyOneDuplicate()
        {
            Character character = CreateCharacter();
            character.AddItem("Wood");
            character.AddItem("Wood");
            character.RemoveItem("Wood");
            Assert.That(character.Inventory, Is.EqualTo(new[] { "Wood" }));
            character.RemoveItem("Wood");
            Assert.That(character.Inventory, Is.Empty);
        }

        [Test]
        public void Inventory_CannotBeModifiedDirectly()
        {
            Character character = CreateCharacter();
            character.AddItem("Key");

            List<string> inventory = character.Inventory;
            inventory[0] = "";
            inventory.Add("Potion");
            inventory.Clear();

            Assert.That(character.Inventory, Is.EqualTo(new[] { "Key" }));
        }

        [Test]
        public void Constructor_DoesNotShareInventoryReference()
        {
            List<string> inventory = new List<string> { "Key" };
            Character character = new Character("Aria", "Mage", 100, 1, 0, 50, 12, 5, inventory);
            inventory[0] = "";
            inventory.Add("Potion");
            inventory.Clear();
            Assert.That(character.Inventory, Is.EqualTo(new[] { "Key" }));
        }

        [Test]
        public void ToString_ContainsCurrentCharacteristics()
        {
            Character character = CreateCharacter();
            character.GetDamage(20);
            character.AddGold(10);
            character.AddExperience(15);
            character.UpgradeLevel();
            character.AddItem("Key");
            character.AddItem("Potion");
            string result = character.ToString();

            Assert.Multiple(() =>
            {
                Assert.That(result, Does.Contain("Aria (Mage)"));
                Assert.That(result, Does.Contain("Уровень: 2 (опыт: 15)"));
                Assert.That(result, Does.Contain("80/100"));
                Assert.That(result, Does.Contain("Золото: 60"));
                Assert.That(result, Does.Contain("сила — 12"));
                Assert.That(result, Does.Contain("защита — 5"));
                Assert.That(result, Does.Contain("Инвентарь: Key, Potion"));
            });
        }

        [Test]
        public void ToString_WorksWithEmptyInventory()
        {
            Character character = CreateCharacter();
            Assert.That(character.ToString(), Does.Contain("Инвентарь:"));
        }

        [TestCase("Aria|Mage|100|1|0|50|12|5|")]
        [TestCase("Aria|Mage|100|1|0|50|12|5| ")]
        [TestCase("Aria|Mage|100|1|0|50|12|5|\n")]
        public void ReadCharacterFromFileNonJson_LoadsEmptyInventory(string contents)
        {
            Character character = ReadFromText(contents);

            Assert.Multiple(() =>
            {
                Assert.That(character.Name, Is.EqualTo("Aria"));
                Assert.That(character.CharacterClass, Is.EqualTo("Mage"));
                Assert.That(character.MaxHealth, Is.EqualTo(100));
                Assert.That(character.Health, Is.EqualTo(100));
                Assert.That(character.Level, Is.EqualTo(1));
                Assert.That(character.Experience, Is.Zero);
                Assert.That(character.Gold, Is.EqualTo(50));
                Assert.That(character.Strength, Is.EqualTo(12));
                Assert.That(character.Defence, Is.EqualTo(5));
                Assert.That(character.Inventory, Is.Empty);
            });
        }

        [TestCase("Aria|Mage|100|1|0|50|12|5|Key,Potion")]
        [TestCase("Aria|Mage|100|1|0|50|12|5|Key,Potion\n")]
        [TestCase("Aria|Mage|100|1|0|50|12|5|Key,Potion\r\n")]
        public void ReadCharacterFromFileNonJson_LoadsInventory(string contents)
        {
            Character character = ReadFromText(contents);
            Assert.That(character.Inventory, Is.EqualTo(new[] { "Key", "Potion" }));
        }

        [Test]
        public void ReadCharacterFromFileNonJson_LoadsDuplicateItems()
        {
            Character character = ReadFromText("Aria|Mage|100|1|0|50|12|5|Stone,Wood,Wood");
            Assert.That(character.Inventory, Is.EqualTo(new[] { "Stone", "Wood", "Wood" }));
        }

        [Test]
        [Category("EdgeCases")]
        public void Constructor_RejectsWhitespaceName()
        {
            Assert.Catch<ArgumentException>(() =>
                new Character("   ", "Mage", 100, 1, 0, 50, 12, 5, new List<string>()));
        }

        [Test]
        [Category("EdgeCases")]
        public void AddItem_RejectsWhitespaceItem()
        {
            Character character = CreateCharacter();
            Assert.Throws<InvalidOperationException>(() => character.AddItem("   "));
            Assert.That(character.Inventory, Is.Empty);
        }

        [TestCase("")]
        [TestCase("Aria|Mage")]
        [TestCase("Aria|Mage|abc|1|0|50|12|5|")]
        public void ReadCharacterFromFileNonJson_RejectsInvalidFile(string contents)
        {
            Assert.Catch<Exception>(() => ReadFromText(contents));
        }

        [Test]
        public void ReadCharacterFromFileNonJson_RejectsMissingFile()
        {
            string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt");
            Assert.Throws<FileNotFoundException>(() => ReadFromFile(path));
        }

        private static void TryIncreaseAtLimit(TestDelegate action)
        {
            try
            {
                action();
            }
            catch (OverflowException)
            {
            }
            catch (ArgumentException)
            {
            }
        }

        private static Character ReadFromText(string contents)
        {
            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(path, contents);
                return ReadFromFile(path);
            }
            finally
            {
                File.Delete(path);
            }
        }

        private static Character ReadFromFile(string path)
        {
            Type program = typeof(Character).Assembly.GetType("CharacterRPG.Program", true)!;
            MethodInfo method = program.GetMethod(
                "ReadCharacterFromFileNonJson", BindingFlags.Public | BindingFlags.Static)!;

            try
            {
                return (Character)method.Invoke(null, new object[] { path })!;
            }
            catch (TargetInvocationException exception) when (exception.InnerException != null)
            {
                ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
                throw;
            }
        }
    }
}
