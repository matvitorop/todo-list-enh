using todo_list_enh.Server.Models.Domain;
using todo_list_enh.Server.Models.DTO.Journal;

namespace todo_list_enh.Server.Mapping
{
    public static class JournalMapper
    {
        public static JournalDTO ToDto(this Journal journal) => new()
        {
            Id = journal.Id,
            UserId = journal.UserId,
            Title = journal.Title,
            Description = journal.Description,
            CreatedAt = journal.CreatedAt
        };

        public static Journal ToEntity(this AddJournalDTO dto) => new()
        {
            Title = dto.Title,
            Description = dto.Description
        };
    }
}
