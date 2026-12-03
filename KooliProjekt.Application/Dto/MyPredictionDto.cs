using System;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Dto
{
    // Sisseloginud kasutaja enda ennustus koos mängu andmete ja tulemusega (ennustuste ajalugu)
    public class MyPredictionDto
    {
        public int Id { get; set; }

        public int MatchId { get; set; }
        public string TournamentName { get; set; }
        public MatchStage Stage { get; set; }
        public DateTime MatchStartTime { get; set; }

        public int? HomeTeamId { get; set; }
        public string HomeTeamName { get; set; }
        public int? AwayTeamId { get; set; }
        public string AwayTeamName { get; set; }

        public int PredictedHomeGoals { get; set; }
        public int PredictedAwayGoals { get; set; }
        public DateTime PredictedAt { get; set; }

        // Tegelik tulemus ja punktid on teada alles pärast mängu (null)
        public int? ActualHomeGoals { get; set; }
        public int? ActualAwayGoals { get; set; }
        public int? Points { get; set; }

        // true, kui ennustust saab veel muuta või tühistada (mäng pole alanud)
        public bool CanChange { get; set; }
    }
}
