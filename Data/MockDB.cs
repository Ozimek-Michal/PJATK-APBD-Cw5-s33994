using train.Models;
namespace train.Data;

public class MockDB
{
    public static List<Room> Rooms = [
        new Room() { Id = 1, Name = "Aula Główna", BuildingCode = "A", Floor = 0, Capacity = 100, HasProjector = true, IsActive = true },
        new Room() { Id = 2, Name = "Lab 204", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true, IsActive = true },
        new Room() { Id = 3, Name = "Salka 10", BuildingCode = "A", Floor = 1, Capacity = 8, HasProjector = false, IsActive = true },
        new Room() { Id = 4, Name = "Magazyn", BuildingCode = "C", Floor = -1, Capacity = 0, HasProjector = false, IsActive = false }
    ];

    public static List<Reservation> Reservations = [
        new Reservation() { Id = 1, RoomId = 1, OrganizerName = "Jan Nowak", Topic = "Wykład", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(11, 0), Status = "confirmed" },
        new Reservation() { Id = 2, RoomId = 2, OrganizerName = "Anna Kowalska", Topic = "Warsztaty", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(12, 0), EndTime = new TimeOnly(14, 0), Status = "planned" },
        new Reservation() { Id = 3, RoomId = 1, OrganizerName = "Piotr Wiśniewski", Topic = "Szkolenie BHP", Date = new DateOnly(2026, 5, 11), StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(15, 0), Status = "confirmed" },
        new Reservation() { Id = 4, RoomId = 2, OrganizerName = "Katarzyna Lewandowska", Topic = "Spotkanie zespołu", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(11, 0), Status = "planned" },
        new Reservation() { Id = 5, RoomId = 3, OrganizerName = "Marek Zieliński", Topic = "Konsultacje projektowe", Date = new DateOnly(2026, 5, 12), StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(11, 30), Status = "cancelled" },
        new Reservation() { Id = 6, RoomId = 1, OrganizerName = "Ewa Wójcik", Topic = "Konferencja IT", Date = new DateOnly(2026, 5, 15), StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(17, 0), Status = "confirmed" }
    ];
}