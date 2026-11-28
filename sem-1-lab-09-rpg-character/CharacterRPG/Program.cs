using Newtonsoft.Json;

namespace CharacterRPG;
internal class Program
{
    static void Main()
    {
        try
        {
            Character player = ReadCharacterFromFileNonJson("..\\..\\..\\character.txt");
            player.GetDamage(10);
            Console.WriteLine(player);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

    }

    public static Character ReadCharacterFromFile(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Не найден файл по пути: {path}");
        }
        string json = File.ReadAllText(path);
        try
        {
            Character character = JsonConvert.DeserializeObject<Character>(json);
            if (character == null)
            {
                throw new NullReferenceException("Файл пустой");
            }
            return character;
        }
        catch (Exception e)
        {
            throw new Exception(e.Message);
        }
    }
    public static Character ReadCharacterFromFileNonJson(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Не найден файл по пути: {path}");
        }

        string[] buffer = File.ReadAllText(path).Split("|");
        try
        {
            string name = buffer[0];
            string characterClass = buffer[1];
            int maxHealth = int.Parse(buffer[2]);
            int level = int.Parse(buffer[3]);
            int experience = int.Parse(buffer[4]);
            int gold = int.Parse(buffer[5]);
            int strength = int.Parse(buffer[6]);
            int defence = int.Parse(buffer[7]);
            List<string> inventory = new List<string>();
            if (!string.IsNullOrEmpty(buffer[8]))
            {
                inventory = buffer[8].Split(",").ToList();
            }

            return new Character(name, characterClass, maxHealth, level, experience, gold, strength, defence, inventory);
        }
        catch (Exception e)
        {
            throw new Exception("Файл повреждён, структура не соблюдена");
        }


    }

    public static void SaveCharacterToFile(string path, Character character)
    {
        
    }
}
