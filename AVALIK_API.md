# Avalik API (lõppkasutaja)

Rakendus: jalgpalli ennustuste mäng. Kasutaja ennustab tulevaste mängude skoore ja kogub punkte
(3 punkti täpse skoori, 1 punkt õige tulemuse eest). Avalik API asub `PublicController`'is
(`/api/Public/...`), selle loogika on kaustas `KooliProjekt.Application/Features/Public`.

## Kasutajad ja õigused

| Kasutaja | E-post | Parool | Õigus |
|---|---|---|---|
| Mart Tamm | mart.tamm@example.com | Parool1! | admin |
| Liis Saar | liis.saar@example.com | Parool2! | tavakasutaja |
| Jaan Kask | jaan.kask@example.com | Parool3! | tavakasutaja |

(Seedi kasutaja nr *n* parool on `Parool<n>!`.) Sisselogimine: `POST /api/Authentication/authenticate`.

* `AdminApiControllerBase` (`[Authorize(Roles = "Admin")]`): Users, Teams, Tournaments, Matches, Predictions.
* `ApiControllerBase` (`[Authorize]`): `PublicController` ja `AuthenticationController`.
* Registreerimine (`POST /api/Public/register`) ja sisselogimine on ainsad anonüümsed toimingud.

## Mida lõppkasutaja saab teha

| Toiming | Päring / käsk | Endpoint |
|---|---|---|
| Registreeru kasutajaks | `RegisterCommand` | `POST /api/Public/register` |
| Vaata oma profiili | `MyProfileQuery` | `GET /api/Public/myprofile` |
| Muuda profiili andmeid | `UpdateMyProfileCommand` | `PUT /api/Public/updatemyprofile` |
| Vaheta parooli | `ChangeMyPasswordCommand` | `POST /api/Public/changemypassword` |
| Sirvi turniire | `BrowseTournamentsQuery` | `GET /api/Public/tournaments` |
| Vaata turniiri mänge | `TournamentDetailsQuery` | `GET /api/Public/tournament/{id}` |
| Vaata mänge, millele saab ennustada | `UpcomingMatchesQuery` | `GET /api/Public/upcomingmatches` |
| Vaata ühte mängu | `MatchDetailsQuery` | `GET /api/Public/match/{id}` |
| Vaata võistkonna lippu | `TeamFlagQuery` | `GET /api/Public/teamflag/{teamId}` |
| Tee ennustus | `MakePredictionCommand` | `POST /api/Public/makeprediction` |
| Muuda oma ennustust | `ChangeMyPredictionCommand` | `PUT /api/Public/changemyprediction` |
| Tühista oma ennustus | `CancelMyPredictionCommand` | `DELETE /api/Public/cancelmyprediction/{predictionId}` |
| Ennustuste ajalugu (kõik / tulevased / varasemad) | `MyPredictionsQuery` | `GET /api/Public/mypredictions?filter=All\|Upcoming\|Past` |
| Vaata ühte oma ennustust | `MyPredictionQuery` | `GET /api/Public/myprediction/{id}` |
| Minu punktid ja koht edetabelis | `MyStatisticsQuery` | `GET /api/Public/mystatistics` |
| Edetabel | `LeaderboardQuery` | `GET /api/Public/leaderboard` |

Lühiteed (nagu õpetaja `CompleteItemCommand`): `ChangeMyPredictionCommand` muudab ainult väravaid,
`CancelMyPredictionCommand` ainult kustutab ennustuse, `ChangeMyPasswordCommand` ainult parooli,
`UpcomingMatchesQuery?onlyWithoutMyPrediction=true` näitab ainult mänge, millele kasutaja pole veel ennustanud.

## Tingimused ja erijuhud

* Ennustada saab ainult mängule, mille mõlemad võistkonnad on teada ja mis pole veel alanud.
* Ühele mängule saab kasutaja teha ainult ühe ennustuse. Teine katse annab vea ja soovitab olemasolevat muuta
  (kaitseb ka andmebaasi unikaalne indeks `UserId + MatchId`).
* Ennustust saab muuta ja tühistada ainult kuni mängu alguseni (hiljem säilivad ajalugu ja punktid).
* Väravad on täisarvud 0..99.
* Registreerimisel ei saa kasutaja endale rolli ega admin-õigust määrata. Profiili muutmisel samuti mitte.
* E-post on unikaalne (registreerimisel ja profiili muutmisel).
* Parooli vahetamiseks tuleb teada vana parooli ja uus peab olema vanast erinev.

## Andmete eraldamine kasutajate vahel

Ükski Public käsk ega päring ei võta kasutaja Id-d kliendilt. Handler küsib selle `IUserProvider.UserId()`
kaudu JWT-st ja filtreerib kõik päringud selle Id järgi (`Where(p => p.UserId == currentUserId)`).
Teise kasutaja ennustuse küsimine annab 404, muutmine/tühistamine annab 400 (`Cannot find your prediction ...`),
st vastus on sama mis olematu ennustuse puhul.

Avalikud andmed (kõigile sisseloginutele): turniirid, mängud ja tulemused, võistkonnad ning edetabel
(ainult nimi ja punktid; e-posti ja teiste ennustusi ei näidata).

## Ajalugu

* Ennustuste ajalugu koos tegeliku tulemuse ja punktidega: `mypredictions?filter=Past`.
* Tulevased ennustused (mida saab veel muuta): `mypredictions?filter=Upcoming`.
* Kokkuvõte ja koht edetabelis: `mystatistics`.

Arved ja maksed, tellimused jms puuduvad, sest sellist andmemudelit selles rakenduses ei ole.

## Punktide arvutamine

Mängu tulemuse salvestamisel (`SaveMatchCommandHandler`) arvutatakse selle mängu ennustustele punktid
(`PredictionScoring`). Kui tulemus muutub, arvutatakse uuesti; kui tulemus eemaldatakse, jäävad punktid tühjaks.

## Testimine

* Admin-päringud: `KooliProjekt.WebAPI/KooliProjekt.WebAPI.http` (alguses admin-sisselogimine)
* Lõppkasutaja päringud kahe kasutajaga (enda ja teise kasutaja andmed): `KooliProjekt.WebAPI/Public.http`

## Loendite filtreerimine

Kõik loendeid tagastavad päringud (`BrowseTournamentsQuery`, `UpcomingMatchesQuery`, `MyPredictionsQuery`,
`LeaderboardQuery`) võtavad vastu valikulisi filtreid, mida saab omavahel kombineerida. Admin-loendid
(`/api/Teams|Tournaments|Matches|Predictions|Users/list`) toimivad samamoodi. Parameetrid antakse päringu aadressis
(`?stage=Final&teamName=ia`), kontroller seob need päringu klassiga (`[FromQuery]`). Lehekülje vaikeväärtused on `page=1`, `pageSize=10`.

| Päring | Filtrid |
|---|---|
| `tournaments` | `search` (nimi), `teamId`, `hasUpcomingMatches` (erijuht), `matchCountFrom` / `matchCountTo` (vahemik) |
| `upcomingmatches` | `tournamentId`, `stage`, `teamName`, `startFrom` / `startTo` (vahemik), `onlyWithoutMyPrediction` (erijuht) |
| `mypredictions` | `filter` (All / Upcoming / Past), `tournamentId`, `stage`, `teamName`, `predictedFrom` / `predictedTo`, `pointsFrom` / `pointsTo`, `isScored` (erijuht) |
| `leaderboard` | `name`, `totalPointsFrom` / `totalPointsTo`, `onlyMe` (erijuht). Koht arvutatakse alati kõigi osalejate peale, filtrid kohti ei muuda. |

* Fikseeritud väärtus: nt `tournamentId`, `stage`. Vahemik: `...From` / `...To` (`...To` on kaasa arvatud, kuupäeva puhul kogu see päev).
* Erijuht: kolmeseisundiline `bool?` (puudub = ei filtreeri, `true`, `false`), nt `isScored`, `hasUpcomingMatches`.
* Kui filtrite kombinatsioon ei saa mitte ühtegi rida tagastada (nt `startFrom` on hilisem kui `startTo`, `pointsFrom=4`,
  `isScored=false&pointsFrom=1`, id <= 0), tagastab handler kohe `PagedResult<T>.Empty(pageSize)` ja andmebaasi ei pöörduta.
* Filtrite näited on failides `KooliProjekt.WebAPI/Public.http` ja `KooliProjekt.WebAPI/KooliProjekt.WebAPI.http` (jaotis "FILTRID").

