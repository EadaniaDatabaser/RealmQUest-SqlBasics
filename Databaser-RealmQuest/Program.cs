using Microsoft.Data.Sqlite;

// Del 1 - Opret SaveGame.db, opret tabellen og indsæt startdata.
string saveGamePath = Path.Combine(AppContext.BaseDirectory, "SaveGame.db");

// Del 2 - Åbn RealmQuest.db, og udfør forespørgsler og ændringer.
string realmQuestPath = Path.Combine(AppContext.BaseDirectory, "RealmQuest.db");
