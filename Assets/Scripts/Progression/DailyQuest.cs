using System;
using UnityEngine;

namespace GorrilaGore.Progression
{
    [Serializable]
    [CreateAssetMenu(fileName = "DailyQuest", menuName = "GORRILA GORE/Daily Quest")]
    public sealed class DailyQuest : ScriptableObject
    {
        [SerializeField] private string questId;
        [SerializeField] private string title;
        [SerializeField, Min(1)] private int targetAmount = 1;
        [SerializeField, Min(0)] private int voltsReward;
        [SerializeField, Min(0)] private int xpReward;

        public string QuestId => questId;
        public string Title => title;
        public int TargetAmount => targetAmount;
        public int VoltsReward => voltsReward;
        public int XpReward => xpReward;

        public bool IsComplete(int progress)
        {
            return progress >= targetAmount;
        }
    }
}
