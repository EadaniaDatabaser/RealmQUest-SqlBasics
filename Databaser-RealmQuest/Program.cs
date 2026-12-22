using Microsoft.Data.Sqlite;

InitializeSaveGame();
RunRealmQuest();

static void InitializeSaveGame()
{
    Console.WriteLine("Del 1 - SaveGame");

    var builder = new SqliteConnectionStringBuilder
    {
        DataSource = Path.Combine(AppContext.BaseDirectory, "SaveGame.db"),
        Mode = SqliteOpenMode.ReadWriteCreate
    };

    using var connection = new SqliteConnection(builder.ToString());
    connection.Open();

    using var createTable = connection.CreateCommand();
    createTable.CommandText = """
        CREATE TABLE IF NOT EXISTS SaveGame (
            SaveID INTEGER PRIMARY KEY,
            CharacterName TEXT NOT NULL,
            Level INTEGER NOT NULL,
            PlayTime INTEGER NOT NULL
        );
        """;
    createTable.ExecuteNonQuery();

    using var seed = connection.CreateCommand();
    seed.CommandText = """
        INSERT INTO SaveGame (SaveID, CharacterName, Level, PlayTime)
        VALUES (1, 'Arin', 1, 120),
               (2, 'Bera', 2, 300)
        ON CONFLICT (SaveID) DO NOTHING;
        """;
    int addedSaves = seed.ExecuteNonQuery();
    Console.WriteLine($"Tilføjede saves: {addedSaves}");
}

static void RunRealmQuest()
{
    Console.WriteLine("\nDel 2 - RealmQuest");

    var builder = new SqliteConnectionStringBuilder
    {
        DataSource = Path.Combine(AppContext.BaseDirectory, "RealmQuest.db"),
        Mode = SqliteOpenMode.ReadWrite,
        ForeignKeys = true
    };

    using var connection = new SqliteConnection(builder.ToString());
    connection.Open();

    // 1. Udskriv navn og level for alle Characters.
    PrintCharacters(connection);

    // 2. Hent antallet af Characters.
    using var count = connection.CreateCommand();
    count.CommandText = "SELECT COUNT(*) FROM Character;";
    long characterCount = (long)count.ExecuteScalar()!;
    Console.WriteLine($"Antal Characters: {characterCount}");

    // 3. Slå Arin op i den udleverede RealmQuest-database.
    int characterId = 1;
    if (!PrintCharacter(connection, characterId))
    {
        return;
    }

    // 4. Indsæt en Player med et nyt brugernavn og en ny e-mail ved hver kørsel.
    string username = $"exercise_{Guid.NewGuid():N}";
    using var insert = connection.CreateCommand();
    insert.CommandText = """
        INSERT INTO Player (Username, Email, CreatedDate)
        VALUES (@username, @email, @createdDate);
        """;
    insert.Parameters.AddWithValue("@username", username);
    insert.Parameters.AddWithValue("@email", $"{username}@example.com");
    insert.Parameters.AddWithValue("@createdDate", DateTime.Today.ToString("yyyy-MM-dd"));

    int insertedPlayers = insert.ExecuteNonQuery();
    if (insertedPlayers != 1)
    {
        Console.WriteLine($"Forventede at indsætte én Player. Indsatte rækker: {insertedPlayers}");
        return;
    }

    using var getPlayerId = connection.CreateCommand();
    getPlayerId.CommandText = "SELECT last_insert_rowid();";
    long playerId = (long)getPlayerId.ExecuteScalar()!;
    Console.WriteLine($"Oprettet Player med ID {playerId}");

    // 5. Hent XP før og efter opdateringen.
    using var getXp = connection.CreateCommand();
    getXp.CommandText = "SELECT XP FROM Character WHERE CharacterID = @id;";
    getXp.Parameters.AddWithValue("@id", characterId);
    object? xpBefore = getXp.ExecuteScalar();

    using var update = connection.CreateCommand();
    update.CommandText = "UPDATE Character SET XP = XP + 100 WHERE CharacterID = @id;";
    update.Parameters.AddWithValue("@id", characterId);
    int updatedCharacters = update.ExecuteNonQuery();

    object? xpAfter = getXp.ExecuteScalar();
    Console.WriteLine($"Opdaterede Characters: {updatedCharacters}. XP før: {xpBefore}, efter: {xpAfter}");

    // 6. Slet kun den Player, der blev indsat i trin 4.
    using var delete = connection.CreateCommand();
    delete.CommandText = "DELETE FROM Player WHERE PlayerID = @id;";
    delete.Parameters.AddWithValue("@id", playerId);
    int deletedPlayers = delete.ExecuteNonQuery();
    Console.WriteLine($"Slettede Players: {deletedPlayers} (PlayerID {playerId})");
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

static bool PrintCharacter(SqliteConnection connection, int characterId)
{
    using var command = connection.CreateCommand();
    command.CommandText = "SELECT Name, Level FROM Character WHERE CharacterID = @id;";
    command.Parameters.AddWithValue("@id", characterId);
    using var reader = command.ExecuteReader();

    if (!reader.Read())
    {
        Console.WriteLine($"Character {characterId} blev ikke fundet.");
        return false;
    }

    string name = reader.GetString(0);
    int level = reader.GetInt32(1);
    Console.WriteLine($"Valgt Character: {name}, level {level}");
    return true;
}
