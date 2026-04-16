using Task5.Models;

namespace Task5.Data;

public static class InMemoryDataStore
{
    public static List<Room> Rooms { get; } =
    [
        new Room { Id = 1, Name = "Alpha 101", BuildingCode = "A", Floor = 1, Capacity = 18, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Beta Lab", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true, IsActive = true },
        new Room { Id = 3, Name = "Gamma Hall", BuildingCode = "A", Floor = 3, Capacity = 40, HasProjector = false, IsActive = true },
        new Room { Id = 4, Name = "Delta Studio", BuildingCode = "C", Floor = 1, Capacity = 12, HasProjector = true, IsActive = false },
        new Room { Id = 5, Name = "Epsilon Room", BuildingCode = "B", Floor = 4, Capacity = 30, HasProjector = false, IsActive = true }
    ];

    public static List<Reservation> Reservations { get; } =
    [
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Anna Kowalska", Topic = "Intro to APIs", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(11, 0), Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 2, OrganizerName = "Mark Jensen", Topic = "REST Workshop", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(12, 30), Status = "planned" },
        new Reservation { Id = 3, RoomId = 3, OrganizerName = "Sara Novak", Topic = "Consultation Session", Date = new DateOnly(2026, 5, 11), StartTime = new TimeOnly(13, 0), EndTime = new TimeOnly(14, 30), Status = "confirmed" },
        new Reservation { Id = 4, RoomId = 2, OrganizerName = "Tom Becker", Topic = "Architecture Review", Date = new DateOnly(2026, 5, 12), StartTime = new TimeOnly(8, 30), EndTime = new TimeOnly(10, 0), Status = "cancelled" },
        new Reservation { Id = 5, RoomId = 5, OrganizerName = "Julia Smith", Topic = "Testing Clinic", Date = new DateOnly(2026, 5, 13), StartTime = new TimeOnly(15, 0), EndTime = new TimeOnly(17, 0), Status = "confirmed" }
    ];
}
