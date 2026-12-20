using System.Text.Json.Serialization;

namespace ClinicMangementSystem.Entities.Enums
{
    // Accepts "Male"/"Female" (or 0/1) in JSON requests
    [JsonConverter(typeof(JsonStringEnumConverter<Gender>))]
    public enum Gender
    {
        Male,
        Female
    }
}
