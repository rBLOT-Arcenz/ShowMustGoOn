using System;

namespace ShowMustGoOn.Band;

public class MusicianProgress
{
    private readonly int[] _xpPerLevel;

    public int Xp { get; private set; }
    public int Level { get; private set; }
    public int XpInLevel { get; private set; }
    public int XpToNextLevel { get; private set; }
    public int MaxLevel { get { return _xpPerLevel.Length + 1; } }

    public MusicianProgress(int[] xpPerLevel, int startingLevel = 1)
    {
        if (xpPerLevel == null)
        {
            throw new ArgumentException("xpPerLevel must not be null");
        }

        foreach (int cost in xpPerLevel)
        {
            if (cost <= 0)
            {
                throw new ArgumentException("each xpPerLevel entry must be > 0");
            }
        }

        _xpPerLevel = xpPerLevel;
        Xp = GetXpForLevel(Math.Clamp(startingLevel, 1, MaxLevel));
        UpdateLevel();
    }

    public void AddXp(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        Xp += amount;
        UpdateLevel();
    }

    private int GetXpForLevel(int level)
    {
        int xp = 0;
        for (int i = 0; i < level - 1; i++)
        {
            xp += _xpPerLevel[i];
        }

        return xp;
    }

    private void UpdateLevel()
    {
        int level = 1;
        int remainingXp = Xp;
        while (level < MaxLevel && remainingXp >= _xpPerLevel[level - 1])
        {
            remainingXp -= _xpPerLevel[level - 1];
            level++;
        }

        Level = level;

        if (level == MaxLevel)
        {
            XpInLevel = 0;
            XpToNextLevel = 0;
        }
        else
        {
            XpInLevel = remainingXp;
            XpToNextLevel = _xpPerLevel[level - 1];
        }
    }
}
