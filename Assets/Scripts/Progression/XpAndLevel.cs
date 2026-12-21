using UnityEngine;

namespace GorrilaGore.Progression
{
    public static class XpAndLevel
    {
        public static int CalculateLevel(int xp)
        {
            if (xp < 0)
            {
                return 1;
            }
            int level = 1;
            int xpNeeded = 100;
            int remaining = xp;
            while (remaining >= xpNeeded)
            {
                remaining -= xpNeeded;
                level++;
                xpNeeded = Mathf.RoundToInt(xpNeeded * 1.18f);
            }
            return level;
        }

        public static int ExperienceForNextLevel(int xp)
        {
            int level = CalculateLevel(xp);
            int previousRequirement = 100;
            for (int i = 1; i < level; i++)
            {
                previousRequirement = Mathf.RoundToInt(previousRequirement * 1.18f);
            }
            return previousRequirement;
        }
    }
}
