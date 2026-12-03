namespace Bajaj.Corporate.Events.Domain;

public enum LocationType
{
    Physical,
    Virtual,
    Hybrid
}

public enum EventStatus
{
    Draft,
    Published,
    Ongoing,
    Completed,
    Cancelled
}

public enum RegistrationStatus
{
    Registered,
    Waitlisted,
    Cancelled,
    Attended,
    NoShow
}
