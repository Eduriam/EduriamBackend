namespace Eduriam.Application.Config
{
    public class LearningSettings
    {
        public long SessionLengthMs { get; set; }
        public double TimeForNewItems {  get; set; }
        public Dictionary<string, int> ExercisesInSession { get; set; }
        public List<int> LevelThresholds { get; set; }
        public int CoinsForExercise { get; set; }
        public int XpForExercise { get; set; }
        public int BoostInterval {  get; set; }
        public int BoostRepetitions { get; set; }
        public double BoostEasiness { get; set; }
    }
}
