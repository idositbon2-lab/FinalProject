using SQLite;

namespace FindField.Models;

[Table("FieldCheckIns")]
public sealed class FieldCheckIn
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed("IX_FieldCheckIns_FieldId_CheckedInAtUtc", 1)]
    public int FieldId { get; set; }

    [Indexed]
    public int UserId { get; set; }

    [Indexed("IX_FieldCheckIns_FieldId_CheckedInAtUtc", 2)]
    public DateTime CheckedInAtUtc { get; set; }
}
