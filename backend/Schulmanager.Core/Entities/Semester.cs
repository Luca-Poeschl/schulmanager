using System.Text.Json.Serialization;

namespace Schulmanager.Core.Entities;

// Damit man per Übergabeparameter ein Halbjahr übergeben kann und es richtig verarbeitet wird
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Semester
{
    Halbjahr1,
    Halbjahr2,
}