using System;

namespace KooliProjekt.Application.Dto
{
    // Sisseloginud kasutaja ennustus mängu juures (mängude nimekirjas)
    public class MyPredictionSummaryDto
    {
        public int Id { get; set; }
        public int HomeTeamGoals { get; set; }
        public int AwayTeamGoals { get; set; }
        public DateTime PredictedAt { get; set; }

        // null kuni mäng pole läbi ja tulemus sisestatud
        public int? Points { get; set; }
    }
}
