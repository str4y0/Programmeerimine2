using System.Collections.Generic;

namespace KooliProjekt.Application.Dto
{
    // Turniir koos mängudega, nagu lõppkasutaja seda näeb (iga mängu juures on kasutaja enda ennustus)
    public class PublicTournamentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public IList<PublicMatchDto> Matches { get; set; }

        public PublicTournamentDto()
        {
            Matches = new List<PublicMatchDto>();
        }
    }
}
