using System.Globalization;

namespace AmericanAirlines.FleetManagement.u202422620.Shared.Interfaces.REST.Localization;

public sealed class ApiMessageLocalizer
{
    public string Get(string key)
    {
        var isEnglish = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("en", StringComparison.OrdinalIgnoreCase);

        return (key, isEnglish) switch
        {
            ("AircraftRequiresMaintenance", true) => "Aircraft requires maintenance",
            ("AircraftRequiresMaintenance", false) => "La aeronave requiere mantenimiento",
            ("AircraftNotReady", true) => "Aircraft is not ready for flight",
            ("AircraftNotReady", false) => "La aeronave no está lista para el vuelo",
            ("AircraftNotFound", true) => "Aircraft was not found",
            ("AircraftNotFound", false) => "No se encontró la aeronave",
            ("FlightNotFound", true) => "Flight was not found",
            ("FlightNotFound", false) => "No se encontró el vuelo",
            ("InvalidDepartureTime", true) => "DepartureTime must use yyyy-MM-dd HH:mm:ss",
            ("InvalidDepartureTime", false) => "DepartureTime debe usar el formato yyyy-MM-dd HH:mm:ss",
            ("DepartureTimeInFuture", true) => "DepartureTime cannot be later than the current UTC time",
            ("DepartureTimeInFuture", false) => "DepartureTime no puede ser posterior a la hora UTC actual",
            ("InvalidFlightStatus", true) => "FlightStatus must be SCHEDULED, IN_FLIGHT, COMPLETED, or CANCELLED",
            ("InvalidFlightStatus", false) => "FlightStatus debe ser SCHEDULED, IN_FLIGHT, COMPLETED o CANCELLED",
            ("ValidationFailed", true) => "The request contains invalid values",
            ("ValidationFailed", false) => "La solicitud contiene valores no válidos",
            ("InvalidField", true) => "The value is invalid",
            ("InvalidField", false) => "El valor no es válido",
            (_, true) => "An unexpected error occurred",
            _ => "Ocurrió un error inesperado"
        };
    }
}
