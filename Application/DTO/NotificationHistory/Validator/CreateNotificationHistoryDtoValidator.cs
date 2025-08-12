using FluentValidation;

namespace Application.DTO.NotificationHistory.Validator
{
    public class CreateNotificationHistoryDtoValidator : AbstractValidator<CreateNotificationHistoryDto>
    {
        public CreateNotificationHistoryDtoValidator()
        {
            RuleFor(p => p.NotificationId).NotEmpty().WithMessage("{PropertyName} is required.");
        }
    }
}