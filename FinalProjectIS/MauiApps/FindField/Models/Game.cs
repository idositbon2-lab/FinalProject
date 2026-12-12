using SQLite;

namespace FindField.Models;

[Table("Games")]
public sealed class Game
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int FieldId { get; set; }

    [Indexed]
    public int OrganizerId { get; set; }

    [Indexed]
    public DateTime StartsAtUtc { get; set; }

    public int MinimumAge { get; set; }
    public int MaximumAge { get; set; }
    public int MaxPlayers { get; set; }
}
