using System.ComponentModel.DataAnnotations;
using APBD5.Models;

namespace APBD5.DTOs;

public class CreateReservationDto : IValidatableObject
{
    public int RoomId { get; set; }

    [Required(ErrorMessage = "OrganizerName is required.")]
    [MaxLength(100)]
    public string OrganizerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Topic is required.")]
    [MaxLength(200)]
    public string Topic { get; set; } = string.Empty;

    public DateOnly Date { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public ReservationStatus Status { get; set; } = ReservationStatus.Planned;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndTime <= StartTime)
            yield return new ValidationResult(
                "EndTime must be later than StartTime.",
                new[] { nameof(EndTime) });
    }
}
