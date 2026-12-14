using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace VTest.Models;

public enum NoteMode { View, Create, Edit }

public class NoteViewModel : IValidatableObject
{
    public const int MaxTagLength = 100;

    [BindNever]
    public int Id { get; set; }

    [BindNever]
    public NoteMode Mode { get; set; }

    /// <summary>Existing tag names offered in the tag window.</summary>
    [BindNever]
    public List<string> AllTags { get; set; } = [];

    [Required(ErrorMessage = "Enter a name."), StringLength(200)]
    public string? Name { get; set; }

    public string? Content { get; set; }

    public List<string> Tags { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Tags.Any(t => string.IsNullOrWhiteSpace(t) || t.Trim().Length > MaxTagLength))
        {
            yield return new ValidationResult($"Tag names must have 1 to {MaxTagLength} characters.", [nameof(Tags)]);
        }
    }
}
