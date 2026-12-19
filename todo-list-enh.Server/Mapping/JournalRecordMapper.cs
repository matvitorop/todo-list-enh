using todo_list_enh.Server.Models.Domain;
using todo_list_enh.Server.Models.DTO.JournalRecord;

namespace todo_list_enh.Server.Mapping
{
    public static class JournalRecordMapper
    {
        public static JournalRecordDTO ToDto(this JournalRecord record) => new()
        {
            Id = record.Id,
            JournalId = record.JournalId,
            Content = record.Content,
            RecordDate = record.RecordDate
        };

        public static JournalRecord ToEntity(this AddJournalRecordDTO dto) => new()
        {
            JournalId = dto.JournalId,
            Content = dto.Content
        };
    }
}
