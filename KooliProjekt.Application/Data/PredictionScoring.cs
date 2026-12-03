using System;

namespace KooliProjekt.Application.Data
{
    // Ennustuse punktide arvutamise reegel ühes kohas (kasutavad SeedData ja mängu tulemuse salvestamine)
    public static class PredictionScoring
    {
        // 3 punkti täpse skoori eest
        public const int ExactScorePoints = 3;

        // 1 punkt õige tulemuse (kodu võit / viik / külaliste võit) eest
        public const int CorrectOutcomePoints = 1;

        public static int Calculate(int predictedHomeGoals, int predictedAwayGoals, int actualHomeGoals, int actualAwayGoals)
        {
            if (predictedHomeGoals == actualHomeGoals && predictedAwayGoals == actualAwayGoals)
            {
                return ExactScorePoints;
            }

            var predicted = Math.Sign(predictedHomeGoals - predictedAwayGoals);
            var actual = Math.Sign(actualHomeGoals - actualAwayGoals);

            return predicted == actual ? CorrectOutcomePoints : 0;
        }
    }
}
