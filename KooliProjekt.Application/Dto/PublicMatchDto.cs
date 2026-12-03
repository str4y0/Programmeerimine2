using System;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Dto
{
    // Mäng, nagu lõppkasutaja seda näeb
    public class PublicMatchDto
    {
        public int Id { get; set; }

        public int TournamentId { get; set; }
        public string TournamentName { get; set; }

        public MatchStage Stage { get; set; }
        public DateTime StartTime { get; set; }

        // Võistkond võib olla veel teadmata (null)
        public int? HomeTeamId { get; set; }
        public string HomeTeamName { get; set; }
        public int? AwayTeamId { get; set; }
        public string AwayTeamName { get; set; }

        // Tulemus on teada alles pärast mängu (null)
        public int? HomeTeamGoals { get; set; }
        public int? AwayTeamGoals { get; set; }

        // true, kui sellele mängule saab praegu ennustust teha (võistkonnad teada ja mäng pole alanud)
        public bool CanPredict { get; set; }

        // Sisseloginud kasutaja enda ennustus sellele mängule (null, kui ennustust pole)
        public MyPredictionSummaryDto MyPrediction { get; set; }
    }
}
