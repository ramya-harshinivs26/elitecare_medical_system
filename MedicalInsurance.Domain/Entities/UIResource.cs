namespace MedicalInsurance.Domain.Entities;

public class UIResource : BaseEntity
{
    public Guid Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Culture { get; set; } = "en"; // Support culture explicitly even without multilang feature just in case
}
