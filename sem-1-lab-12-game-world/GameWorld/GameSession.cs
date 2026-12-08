using System.Text;
using GameReplay;

public class GameSession : IReplaySession
{
    private readonly World _world;
    private readonly List<ReplayCell> _targets;
    private readonly StringBuilder _log = new StringBuilder();
    private readonly string _logPath;

    private int _currentStep;
    private ReplayCell? _lastTarget;

    public GameSession(World world, string interactionsPath, string logPath = "game.log")
    {
        _world = world;
        _targets = LoadTargets(interactionsPath);
        _logPath = logPath;
    }

    private static List<ReplayCell> LoadTargets(string path)
    {
        string[] lines = File.ReadAllLines(path);
        List<ReplayCell> targets = new List<ReplayCell>();

        foreach (string line in lines)
        {
            string[] parts = line.Split('|');
            int x = int.Parse(parts[0]);
            int y = int.Parse(parts[1]);
            targets.Add(new ReplayCell(x, y));
        }

        return targets;
    }

    public void Step()
    {
        if (_currentStep >= _targets.Count)
        {
            return;
        }

        ReplayCell target = _targets[_currentStep];
        _lastTarget = target;

        GameObject gameObject = _world.FindAt(target.X, target.Y);
        int previousHealth = _world.Player.Health;
        string result;

        if (gameObject == null)
        {
            result = "Объект для взаимодействия отсутствует.";
        }
        else
        {
            result = gameObject.Interact(_world.Player);
        }

        if (_world.Player.Health != previousHealth)
        {
            result += $" Здоровье: {_world.Player.Health}.";
        }

        _currentStep++;
        _log.AppendGameEvent(_currentStep, target.X, target.Y, result);

        if (_currentStep == _targets.Count)
        {
            _log.AppendLine($"Итоговое здоровье: {_world.Player.Health}.");
            File.WriteAllText(_logPath, _log.ToString());
        }
    }

    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(_world.GetMapRows(), _world.Player.Health, _currentStep, _targets.Count,
            _lastTarget, _log.ToString());
    }
}
