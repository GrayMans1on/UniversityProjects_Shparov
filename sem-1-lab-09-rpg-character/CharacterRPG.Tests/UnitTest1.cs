using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using CharacterRPG;
using NUnit.Framework;

namespace CharacterRPG.Tests
{
    [TestFixture]
    public class Tests
    {
        private static Character CreateCharacter()
        {
            return new Character("Aria", "Mage", 100, 1, 0, 50, 12, 5, new List<string>());
        }

        [Test]
        public void Constructor_SetsCharacteristics()
        {
            Character character = CreateCharacter();

            Assert.That(character.Name, Is.EqualTo("Aria"));
            Assert.That(character.CharacterClass, Is.EqualTo("Mage"));
            Assert.That(character.Health, Is.EqualTo(100));
            Assert.That(character.MaxHealth, Is.EqualTo(100));
            Assert.That(character.Level, Is.EqualTo(1));
            Assert.That(character.Experience, Is.EqualTo(0));
            Assert.That(character.Gold, Is.EqualTo(50));
            Assert.That(character.Strength, Is.EqualTo(12));
            Assert.That(character.Defence, Is.EqualTo(5));
            Assert.That(character.Inventory, Is.Empty);
        }

        [Test]
        public void Constructor_RejectsEmptyName()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new Character("", "Mage", 100, 1, 0, 50, 12, 5, new List<string>()));
            Assert.Throws<ArgumentNullException>(() =>
                new Character("   ", "Mage", 100, 1, 0, 50, 12, 5, new List<string>()));
        }

        [Test]
        public void Constructor_RejectsEmptyClass()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new Character("Aria", "", 100, 1, 0, 50, 12, 5, new List<string>()));
            Assert.Throws<ArgumentNullException>(() =>
                new Character("Aria", "   ", 100, 1, 0, 50, 12, 5, new List<string>()));
        }

        [TestCase(0, 1, 0, 50, 12, 5)]
        [TestCase(-100, 1, 0, 50, 12, 5)]
        [TestCase(100, -1, 0, 50, 12, 5)]
        [TestCase(100, 1, -10, 50, 12, 5)]
        [TestCase(100, 1, 0, -50, 12, 5)]
        [TestCase(100, 1, 0, 50, 0, 5)]
        [TestCase(100, 1, 0, 50, 12, 0)]
        public void Constructor_RejectsInvalidCharacteristics(
            int maxHealth, int level, int experience, int gold, int strength, int defence)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new Character("Aria", "Mage", maxHealth, level, experience, gold, strength, defence,
                    new List<string>()));
        }

        [Test]
        public void Constructor_AllowsZeroGold()
        {
            Character character = new Character("Aria", "Mage", 100, 1, 0, 0, 12, 5, new List<string>());
            Assert.That(character.Gold, Is.Zero);
        }

        [Test]
        public void Constructor_RejectsEmptyItem()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new Character("Aria", "Mage", 100, 1, 0, 50, 12, 5, new List<string> { "" }));
            Assert.Throws<ArgumentNullException>(() =>
                new Character("Aria", "Mage", 100, 1, 0, 50, 12, 5, new List<string> { "   " }));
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
        public void GetDamage_ClampsHealthToZero(int damage)
        {
            Character character = CreateCharacter();
            Assert.Throws<Exception>(() => character.GetDamage(damage));
            Assert.That(character.Health, Is.Zero);
        }

        [TestCase(0)]
        [TestCase(-10)]
        public void GetDamage_RejectsInvalidAmount(int amount)
        {
            Character character = CreateCharacter();
            Assert.Throws<ArgumentException>(() => character.GetDamage(amount));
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

        [Test]
        public void Heal_DoesNotExceedMaxHealth()
        {
            Character character = CreateCharacter();
            character.GetDamage(20);
            character.Heal(int.MaxValue);
            Assert.That(character.Health, Is.EqualTo(character.MaxHealth));
        }

        [TestCase(0)]
        [TestCase(-10)]
        public void Heal_RejectsInvalidAmount(int amount)
        {
            Character character = CreateCharacter();
            character.GetDamage(25);
            Assert.Throws<ArgumentException>(() => character.Heal(amount));
            Assert.That(character.Health, Is.EqualTo(75));
        }

        [Test]
        public void AddExperience_IncreasesExperience()
        {
            Character character = CreateCharacter();
            character.AddExperience(30);
            character.AddExperience(20);
            Assert.That(character.Experience, Is.EqualTo(50));

            Character nearLimit = new Character("Aria", "Mage", 100, 1, int.MaxValue - 5, 50, 12, 5,
                new List<string>());
            Assert.Throws<ArgumentOutOfRangeException>(() => nearLimit.AddExperience(10));
            Assert.That(nearLimit.Experience, Is.EqualTo(int.MaxValue - 5));
        }

        [TestCase(0)]
        [TestCase(-10)]
        public void AddExperience_RejectsInvalidAmount(int amount)
        {
            Character character = CreateCharacter();
            Assert.Throws<ArgumentException>(() => character.AddExperience(amount));
            Assert.That(character.Experience, Is.Zero);
        }

        [Test]
        public void UpgradeLevel_IncreasesLevel()
        {
            Character character = CreateCharacter();
            character.UpgradeLevelByOne();
            Assert.That(character.Level, Is.EqualTo(2));
            character.UpgradeLevel();
            Assert.That(character.Level, Is.EqualTo(3));
            character.UpgradeLevel(3);
            Assert.That(character.Level, Is.EqualTo(6));

            Character nearLimit = new Character("Aria", "Mage", 100, int.MaxValue - 1, 0, 50, 12, 5,
                new List<string>());
            Assert.Throws<ArgumentOutOfRangeException>(() => nearLimit.UpgradeLevel(2));
            Assert.That(nearLimit.Level, Is.EqualTo(int.MaxValue - 1));
        }

        [TestCase(0)]
        [TestCase(-2)]
        public void UpgradeLevel_RejectsInvalidAmount(int amount)
        {
            Character character = CreateCharacter();
            Assert.Throws<ArgumentException>(() => character.UpgradeLevel(amount));
            Assert.That(character.Level, Is.EqualTo(1));
        }

        [Test]
        public void AddGold_IncreasesGold()
        {
            Character character = CreateCharacter();
            character.AddGold(25);
            Assert.That(character.Gold, Is.EqualTo(75));

            Character nearLimit = new Character("Aria", "Mage", 100, 1, 0, int.MaxValue - 5, 12, 5,
                new List<string>());
            Assert.Throws<ArgumentOutOfRangeException>(() => nearLimit.AddGold(10));
            Assert.That(nearLimit.Gold, Is.EqualTo(int.MaxValue - 5));
        }

        [TestCase(0)]
        [TestCase(-10)]
        public void AddGold_RejectsInvalidAmount(int amount)
        {
            Character character = CreateCharacter();
            Assert.Throws<ArgumentException>(() => character.AddGold(amount));
            Assert.That(character.Gold, Is.EqualTo(50));
        }

        [TestCase(20, 30)]
        [TestCase(50, 0)]
        public void TrySpendGold_SpendsGold(int amount, int expected)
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
        public void AddItem_AddsItems()
        {
            Character character = CreateCharacter();
            character.AddItem("Potion");
            character.AddItem("Key");
            Assert.That(character.Inventory, Is.EqualTo(new List<string> { "Potion", "Key" }));
        }

        [Test]
        public void AddItem_RemovesExtraSpaces()
        {
            Character character = CreateCharacter();
            character.AddItem("  Potion  ");
            Assert.That(character.Inventory, Is.EqualTo(new List<string> { "Potion" }));
        }

        [TestCase("")]
        [TestCase("   ")]
        public void AddItem_RejectsEmptyItem(string item)
        {
            Character character = CreateCharacter();
            Assert.Throws<InvalidOperationException>(() => character.AddItem(item));
            Assert.That(character.Inventory, Is.Empty);
        }

        [Test]
        public void RemoveItem_RemovesOneDuplicate()
        {
            Character character = CreateCharacter();
            character.AddItem("Stone");
            character.AddItem("Wood");
            character.AddItem("Wood");
            character.RemoveItem("Wood");
            Assert.That(character.Inventory, Is.EqualTo(new List<string> { "Stone", "Wood" }));
        }

        [Test]
        public void RemoveItem_RemovesLastItem()
        {
            Character character = CreateCharacter();
            character.AddItem("Key");
            character.RemoveItem("  Key  ");
            Assert.That(character.Inventory, Is.Empty);
        }

        [TestCase("Potion")]
        [TestCase("")]
        public void RemoveItem_RejectsInvalidOperation(string item)
        {
            Character character = CreateCharacter();
            character.AddItem("Key");
            Assert.Throws<InvalidOperationException>(() => character.RemoveItem(item));
            Assert.That(character.Inventory, Is.EqualTo(new List<string> { "Key" }));
        }

        [Test]
        public void Inventory_CannotBeChangedDirectly()
        {
            Character character = CreateCharacter();
            character.AddItem("Key");
            List<string> inventory = character.Inventory;
            inventory.Clear();
            inventory.Add("Potion");
            Assert.That(character.Inventory, Is.EqualTo(new List<string> { "Key" }));
        }

        [Test]
        public void Constructor_CopiesInventory()
        {
            List<string> inventory = new List<string> { "Key" };
            Character character = new Character("Aria", "Mage", 100, 1, 0, 50, 12, 5, inventory);
            inventory.Clear();
            Assert.That(character.Inventory, Is.EqualTo(new List<string> { "Key" }));
        }

        [Test]
        public void ToString_ContainsCurrentInformation()
        {
            Character character = CreateCharacter();
            character.GetDamage(20);
            character.AddGold(10);
            character.AddExperience(15);
            character.UpgradeLevel();
            character.AddItem("Key");
            character.AddItem("Potion");
            string result = character.ToString();

            Assert.That(result, Does.Contain("Aria (Mage)"));
            Assert.That(result, Does.Contain("80/100"));
            Assert.That(result, Does.Contain("Уровень: 2 (опыт: 15)"));
            Assert.That(result, Does.Contain("Золото: 60"));
            Assert.That(result, Does.Contain("Инвентарь: Key, Potion"));
        }

        [Test]
        public void ToString_WorksWithEmptyInventory()
        {
            Character character = CreateCharacter();
            Assert.That(character.ToString(), Does.Contain("Инвентарь:"));
        }

        [Test]
        public void ReadCharacterFromFileNonJson_LoadsInventory()
        {
            Character character = ReadFromText("Aria|Mage|100|1|0|50|12|5|Stone,Wood,Wood\n");
            Assert.That(character.Name, Is.EqualTo("Aria"));
            Assert.That(character.Health, Is.EqualTo(100));
            Assert.That(character.Gold, Is.EqualTo(50));
            Assert.That(character.Inventory, Is.EqualTo(new List<string> { "Stone", "Wood", "Wood" }));
        }

        [TestCase("Aria|Mage|100|1|0|50|12|5")]
        [TestCase("Aria|Mage|100|1|0|50|12|5|")]
        [TestCase("Aria|Mage|100|1|0|50|12|5| ")]
        public void ReadCharacterFromFileNonJson_LoadsEmptyInventory(string contents)
        {
            Character character = ReadFromText(contents);
            Assert.That(character.Name, Is.EqualTo("Aria"));
            Assert.That(character.Inventory, Is.Empty);
        }

        [Test]
        public void ReadCharacterFromFileNonJson_RejectsDamagedFile()
        {
            TargetInvocationException exception = Assert.Throws<TargetInvocationException>(() =>
                ReadFromText("Aria|Mage|abc|1|0|50|12|5|Stone"))!;
            Assert.That(exception.InnerException, Is.TypeOf<Exception>());
            Assert.That(exception.InnerException!.Message, Is.EqualTo("Файл повреждён, структура не соблюдена"));
        }

        private static Character ReadFromText(string contents)
        {
            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(path, contents);
                Type program = typeof(Character).Assembly.GetType("CharacterRPG.Program", true)!;
                MethodInfo method = program.GetMethod("ReadCharacterFromFileNonJson")!;
                return (Character)method.Invoke(null, new object[] { path })!;
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
