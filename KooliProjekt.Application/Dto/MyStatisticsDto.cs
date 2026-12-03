namespace KooliProjekt.Application.Dto
{
    // Sisseloginud kasutaja enda statistika
    public class MyStatisticsDto
    {
        public int TotalPoints { get; set; }

        // Mitu ennustust kasutaja on teinud
        public int PredictionsMade { get; set; }

        // Mitu ennustust on juba punktid saanud (mäng on lõppenud ja tulemus sisestatud)
        public int PredictionsScored { get; set; }

        // Täpse skoori ennustused
        public int ExactScores { get; set; }

        // Õige tulemuse (võit / viik), aga vale skooriga ennustused
        public int CorrectOutcomes { get; set; }

        // Koht edetabelis (võrdsete punktidega kasutajatel on sama koht) ja osalejate arv
        public int? Rank { get; set; }
        public int ParticipantCount { get; set; }
    }
}
