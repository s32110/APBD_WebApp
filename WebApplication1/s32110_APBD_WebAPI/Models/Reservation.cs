using System.ComponentModel.DataAnnotations;

namespace s32110_APBD_WebAPI.Models;

public class Reservation : IValidatableObject
{
    public int Id { get; set; }
    
    public int RoomId { get; set; }
    
    [Required]
    [MinLength(1)]
    public string OrganizerName { get; set; } = string.Empty;
    
    [Required]
    [MinLength(1)]
    public string Topic { get; set; } = string.Empty;
    
    public DateOnly Date { get; set; }
    
    public TimeOnly StartTime { get; set; }
    
    public TimeOnly EndTime { get; set; }
    
    [Required]
    public string Status { get; set; } = "planned";
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndTime <= StartTime)
        {
            yield return new ValidationResult(
                "End time must be later than start time",
                new[] { nameof(EndTime) }
            );
        }
    }
    
}