using todo_list_enh.Server.Models.Domain;
using todo_list_enh.Server.Models.DTO.Activity;
using todo_list_enh.Server.Models.DTO.Goal;
using todo_list_enh.Server.Models.DTO.Task;

namespace todo_list_enh.Server.Mapping
{
    public static class ActivityMapper
    {
        public static TActivity ToActivity<TActivity>(this AddActivityDTO dto) where TActivity : class
        {
            object activity = typeof(TActivity) switch
            {
                var t when t == typeof(Week) => new Week { UserId = dto.UserId, StartDate = dto.StartDate },
                var t when t == typeof(Day) => new Day { UserId = dto.UserId, StartDate = dto.StartDate },
                _ => throw new NotSupportedException($"No mapping from {nameof(AddActivityDTO)} to {typeof(TActivity).Name}.")
            };

            return (TActivity)activity;
        }

        public static Models.Domain.Task ToEntity(this AddTaskDTO dto) => new()
        {
            UserId = dto.UserId,
            Title = dto.Title,
            Description = dto.Description,
            IsStrict = dto.IsStrict,
            IsCompleted = dto.IsCompleted,
            IsTemplate = dto.IsTemplate,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime
        };

        public static GoalDTO ToDto(this Goal goal) => new()
        {
            Id = goal.Id,
            UserId = goal.UserId,
            Title = goal.Title,
            Description = goal.Description,
            IsCompleted = goal.IsCompleted,
            IsTemplate = goal.IsTemplate,
            CreatedAt = goal.CreatedAt
        };

        public static Goal ToEntity(this AddGoalDTO dto) => new()
        {
            UserId = dto.UserId,
            Title = dto.Title,
            Description = dto.Description,
            IsCompleted = dto.IsCompleted,
            IsTemplate = dto.IsTemplate,
            CreatedAt = dto.CreatedAt
        };
    }
}
