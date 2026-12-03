namespace KooliProjekt.Application.Dto
{
    // Edetabeli rida. Avalik info: ainult nimi ja punktid (e-posti ega ennustusi teistele ei näidata).
    public class LeaderboardItemDto
    {
        public int Rank { get; set; }
        public string Name { get; set; }
        public int TotalPoints { get; set; }

        // true, kui see rida on sisseloginud kasutaja ise
        public bool IsMe { get; set; }
    }
}
