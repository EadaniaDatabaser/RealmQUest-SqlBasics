using Microsoft.Data.Sqlite;

InitializeSaveGame();
RunRealmQuest();

static void InitializeSaveGame()
{
    Console.WriteLine("Del 1 - SaveGame");

    string databasePath = Path.Combine(AppContext.BaseDirectory, "SaveGame.db");

    // Opret en SqliteConnectionStringBuilder med databasePath som DataSource.
    // Vælg den Mode, der opretter filen, hvis den mangler, og åbn forbindelsen.
    // Opret SaveGame-tabellen, og indsæt to startposter med ExecuteNonQuery().
    // Kør programmet igen, og kontrollér, at eksisterende data bliver bevaret.
}

static void RunRealmQuest()
{
    Console.WriteLine("Del 2 - RealmQuest");

    string databasePath = Path.Combine(AppContext.BaseDirectory, "RealmQuest.db");

    var builder = new SqliteConnectionStringBuilder
    {
        DataSource = databasePath,
        Mode = SqliteOpenMode.ReadWrite,
        ForeignKeys = true
    };

    using var connection = new SqliteConnection(builder.ToString());
    connection.Open();

    // Trin 1 - Eksemplet fra slides: læs navn og level for alle Characters.
    PrintCharacters(connection);

    // Trin 2 - Tæl Characters med ExecuteScalar().
    // Trin 3 - Vælg et CharacterID, og hent navn og level for den Character.
    // Trin 4 - Indsæt en Player, og gem det nye PlayerID.
    // Trin 5 - Læs XP før og efter, at du har lagt 100 XP til.
    // Trin 6 - Slet den nye Player ved hjælp af det gemte PlayerID.
}

static void PrintCharacters(SqliteConnection connection)
{
    using var command = connection.CreateCommand();
    command.CommandText = "SELECT Name, Level FROM Character;";

    using var reader = command.ExecuteReader();
    while (reader.Read())
    {
        string name = reader.GetString(0);
        int level = reader.GetInt32(1);
        Console.WriteLine($"{name}: level {level}");
    }
}
