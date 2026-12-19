using todo_list_enh.Server.Mapping;
using todo_list_enh.Server.Models.Domain;
using todo_list_enh.Server.Models.DTO.JournalRecord;
using todo_list_enh.Server.Repositories.Interfaces;
using todo_list_enh.Server.Services.Interfaces;

namespace todo_list_enh.Server.Services.Implementations
{
    public class JournalRecordService : IJournalRecordService
    {
        private readonly IJournalRecordRepository _journalRecordRepository;
        private readonly IJournalRepository _journalRepository;

        public JournalRecordService(
            IJournalRecordRepository journalRecordRepository,
            IJournalRepository journalRepository)
        {
            _journalRecordRepository = journalRecordRepository;
            _journalRepository = journalRepository;
        }

        public async Task<IEnumerable<JournalRecordDTO>> GetRecordsByJournalAsync(int journalId, int userId)
        {
            var journal = await _journalRepository.GetByIdAsync(journalId);
            if (journal == null || journal.UserId != userId)
                throw new UnauthorizedAccessException("Access denied.");

            var records = await _journalRecordRepository.GetRecordsByJournalIdAsync(journalId);
            return records.Select(r => r.ToDto()).ToList();
        }

        public async Task<JournalRecordDTO?> GetRecordDetailsAsync(int recordId, int userId)
        {
            var record = await _journalRecordRepository.GetByIdAsync(recordId);
            if (record == null) return null;

            var journal = await _journalRepository.GetByIdAsync(record.JournalId);
            if (journal == null || journal.UserId != userId)
                throw new UnauthorizedAccessException("Access denied.");

            return record.ToDto();
        }

        public async Task<JournalRecordDTO> AddRecordAsync(AddJournalRecordDTO recordDTO, int userId)
        {
            var journal = await _journalRepository.GetByIdAsync(recordDTO.JournalId);
            if (journal == null || journal.UserId != userId)
                throw new UnauthorizedAccessException("Access denied.");

            var record = recordDTO.ToEntity();
            record.RecordDate = DateTime.UtcNow;

            await _journalRecordRepository.AddAsync(record);
            return record.ToDto();
        }

        public async Task<bool> DeleteRecordAsync(int recordId, int userId)
        {
            var record = await _journalRecordRepository.GetByIdAsync(recordId);
            if (record == null) return false;

            var journal = await _journalRepository.GetByIdAsync(record.JournalId);
            if (journal == null || journal.UserId != userId)
                throw new UnauthorizedAccessException("Access denied.");

            await _journalRecordRepository.DeleteAsync(record);
            return true;
        }
    }
}
