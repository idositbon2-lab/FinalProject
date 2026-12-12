using SQLite;

namespace FindField.Models;

[Table("GameParticipants")]
public sealed class GameParticipation
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed("UX_GameParticipants_GameId_UserId", 1, Unique = true)]
    public int GameId { get; set; }

    [Indexed("UX_GameParticipants_GameId_UserId", 2, Unique = true)]
    [Indexed]
    public int UserId { get; set; }
}
