using System;

namespace LevelEditor.IO.Data
{
    [Serializable]
    public enum GoalType { ReachGoal, KillAllEnemies }

    [Serializable]
    public class GoalData
    {
        public GoalType goalType;
    }
}