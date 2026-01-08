using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using DeliveryDost.Application.Services;
using DeliveryDost.Domain.Entities;
using DeliveryDost.Infrastructure.Data;

namespace DeliveryDost.Infrastructure.Services;

/// <summary>
/// Implementation of dummy data seeder for development/demo purposes
/// </summary>
public class DummyDataSeeder : IDummyDataSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DummyDataSeeder> _logger;
    private readonly Random _random = new();

    // Sample data arrays
    private readonly string[] _complaintCategories = { "DAMAGE", "THEFT", "DELAY", "BEHAVIOR", "FRAUD", "OTHER" };
    private readonly string[] _severities = { "LOW", "MEDIUM", "HIGH", "CRITICAL" };
    private readonly string[] _complaintStatuses = { "OPEN", "ASSIGNED", "IN_PROGRESS", "RESOLVED", "CLOSED" };
    private readonly string[] _vehicleTypes = { "BIKE", "SCOOTER", "CYCLE", "AUTO", "CAR", "MINI_TRUCK" };

    private readonly string[] _firstNames = { "Rahul", "Priya", "Amit", "Neha", "Vikram", "Anjali", "Suresh", "Meera", "Rajesh", "Kavita", "Deepak", "Sunita", "Arun", "Pooja", "Manoj" };
    private readonly string[] _lastNames = { "Sharma", "Patel", "Singh", "Kumar", "Gupta", "Verma", "Reddy", "Rao", "Joshi", "Mishra", "Agarwal", "Das", "Nair", "Pillai", "Menon" };

    private readonly string[] _complaintSubjects = {
        "Package arrived damaged",
        "Delivery partner was rude",
        "Package not delivered but marked as delivered",
        "Significant delay in delivery",
        "Wrong item delivered",
        "Package missing items",
        "Delivery partner demanded extra payment",
        "Poor packaging caused damage",
        "Delivery to wrong address",
        "Food delivery arrived cold/spoiled"
    };

    private readonly string[] _complaintDescriptions = {
        "I received my package and found that the contents were completely damaged. The box was crushed and the item inside was broken.",
        "The delivery partner was extremely rude and spoke inappropriately when I asked about the delay.",
        "The app shows the package was delivered but I never received it. No one was home and there was no attempt to contact me.",
        "My order was supposed to arrive within 2 hours but it took over 6 hours. This is unacceptable.",
        "I ordered Product A but received Product B. This is a complete waste of my time and money.",
        "The package was supposed to contain 3 items but only 2 were delivered. One item is missing.",
        "The delivery partner asked for extra cash for parking fees which was not part of the order.",
        "The packaging was so poor that the items got wet during transit due to rain.",
        "The package was delivered to the wrong house in my neighborhood. I had to go collect it myself.",
        "The food I ordered arrived completely cold and in a damaged condition. It was inedible."
    };

    public DummyDataSeeder(ApplicationDbContext context, ILogger<DummyDataSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<(bool Success, string Message, int Count)> SeedComplaintsAsync(int count = 10, CancellationToken cancellationToken = default)
    {
        try
        {
            // Get existing users and deliveries to link complaints to
            var users = await _context.Users.Where(u => u.Role != "Admin").Take(50).ToListAsync(cancellationToken);
            var deliveries = await _context.Deliveries.Take(50).ToListAsync(cancellationToken);

            if (!users.Any())
            {
                return (false, "No users found to create complaints for. Please create users first.", 0);
            }

            var complaints = new List<Complaint>();
            var today = DateTime.UtcNow;

            for (int i = 0; i < count; i++)
            {
                var raisedBy = users[_random.Next(users.Count)];
                var delivery = deliveries.Any() ? deliveries[_random.Next(deliveries.Count)] : null;
                var createdAt = today.AddDays(-_random.Next(0, 30)).AddHours(-_random.Next(0, 24));
                var status = _complaintStatuses[_random.Next(_complaintStatuses.Length)];
                var subjectIndex = _random.Next(_complaintSubjects.Length);

                var complaint = new Complaint
                {
                    Id = Guid.NewGuid(),
                    ComplaintNumber = $"CMP-{createdAt:yyyyMMdd}-{(1000 + i):D4}",
                    DeliveryId = delivery?.Id ?? Guid.Empty,
                    RaisedById = raisedBy.Id,
                    RaisedByType = raisedBy.Role ?? "EC",
                    Category = _complaintCategories[_random.Next(_complaintCategories.Length)],
                    Severity = _severities[_random.Next(_severities.Length)],
                    Subject = _complaintSubjects[subjectIndex],
                    Description = _complaintDescriptions[subjectIndex],
                    Status = status,
                    CreatedAt = createdAt,
                    UpdatedAt = status != "OPEN" ? createdAt.AddHours(_random.Next(1, 48)) : createdAt
                };

                // Add resolution for resolved/closed complaints
                if (status == "RESOLVED" || status == "CLOSED")
                {
                    complaint.Resolution = "RESOLVED_WITH_COMPENSATION";
                    complaint.ResolutionNotes = "Issue was investigated and compensation provided to customer.";
                    complaint.ResolvedAt = createdAt.AddHours(_random.Next(24, 72));
                    if (status == "CLOSED")
                    {
                        complaint.ClosedAt = complaint.ResolvedAt.Value.AddHours(_random.Next(1, 24));
                    }
                }

                complaints.Add(complaint);
            }

            await _context.Complaints.AddRangeAsync(complaints, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Seeded {Count} dummy complaints", count);
            return (true, $"Successfully created {count} dummy complaints.", count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error seeding complaints");
            return (false, $"Error seeding complaints: {ex.Message}", 0);
        }
    }

    public async Task<(bool Success, string Message, int Count)> SeedDeliveryPartnersAsync(int count = 15, Guid? dpcmId = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var dpcms = await _context.DPCManagers.Include(d => d.User).ToListAsync(cancellationToken);
            if (!dpcms.Any() && !dpcmId.HasValue)
            {
                return (false, "No DPCMs found. Please create a DPCM first or provide a DPCM ID.", 0);
            }

            var createdCount = 0;
            var today = DateTime.UtcNow;

            for (int i = 0; i < count; i++)
            {
                var firstName = _firstNames[_random.Next(_firstNames.Length)];
                var lastName = _lastNames[_random.Next(_lastNames.Length)];
                var phone = $"98{_random.Next(10000000, 99999999)}";
                var email = $"{firstName.ToLower()}.{lastName.ToLower()}{_random.Next(100, 999)}@example.com";

                // Check if user with this phone already exists
                if (await _context.Users.AnyAsync(u => u.Phone == phone, cancellationToken))
                {
                    continue;
                }

                var userId = Guid.NewGuid();
                var user = new User
                {
                    Id = userId,
                    Phone = phone,
                    Email = email,
                    FullName = $"{firstName} {lastName}",
                    Role = "DP",
                    IsActive = true,
                    IsPhoneVerified = true,
                    CreatedAt = today.AddDays(-_random.Next(10, 180)),
                    UpdatedAt = today
                };

                var selectedDpcm = dpcmId.HasValue
                    ? dpcms.FirstOrDefault(d => d.Id == dpcmId.Value) ?? dpcms.First()
                    : dpcms[_random.Next(dpcms.Count)];

                var dpProfile = new DeliveryPartnerProfile
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    DPCMId = selectedDpcm.Id,
                    FullName = $"{firstName} {lastName}",
                    VehicleType = _vehicleTypes[_random.Next(_vehicleTypes.Length)],
                    DOB = today.AddYears(-_random.Next(20, 45)),
                    Gender = _random.Next(2) == 0 ? "Male" : "Female",
                    Address = "{\"line1\":\"Test Address\",\"city\":\"Mumbai\",\"state\":\"Maharashtra\",\"pincode\":\"400001\"}",
                    Availability = new[] { "24x7", "Part-time", "Weekends" }[_random.Next(3)],
                    PerKmRate = _random.Next(8, 15),
                    PerKgRate = _random.Next(2, 5),
                    MinCharge = _random.Next(30, 50),
                    MaxDistanceKm = _random.Next(10, 30),
                    IsActive = true,
                    IsOnline = _random.Next(10) > 2, // 80% chance of being online
                    LastOnlineAt = today.AddMinutes(-_random.Next(0, 60)),
                    ActivatedAt = user.CreatedAt.AddDays(1),
                    CreatedAt = user.CreatedAt,
                    UpdatedAt = today
                };

                await _context.Users.AddAsync(user, cancellationToken);
                await _context.DeliveryPartnerProfiles.AddAsync(dpProfile, cancellationToken);
                createdCount++;
            }

            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Seeded {Count} dummy delivery partners", createdCount);
            return (true, $"Successfully created {createdCount} dummy delivery partners.", createdCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error seeding delivery partners");
            return (false, $"Error seeding delivery partners: {ex.Message}", 0);
        }
    }

    public async Task<(bool Success, string Message, int Count)> SeedDeliveriesAsync(int count = 8, CancellationToken cancellationToken = default)
    {
        try
        {
            var dpProfiles = await _context.DeliveryPartnerProfiles.Include(d => d.User).Take(20).ToListAsync(cancellationToken);
            var ecUsers = await _context.Users.Where(u => u.Role == "EC").Take(20).ToListAsync(cancellationToken);
            var bcUsers = await _context.Users.Where(u => u.Role == "BC" || u.Role == "DBC").Take(10).ToListAsync(cancellationToken);

            if (!ecUsers.Any() && !bcUsers.Any())
            {
                return (false, "No end consumers or business consumers found to create deliveries for.", 0);
            }

            var deliveries = new List<Delivery>();
            var today = DateTime.UtcNow;
            var statuses = new[] { "CREATED", "ASSIGNED", "ACCEPTED", "PICKED_UP", "IN_TRANSIT", "DELIVERED", "DELIVERED" };

            for (int i = 0; i < count; i++)
            {
                var requestedBy = ecUsers.Any() && bcUsers.Any()
                    ? (_random.Next(2) == 0 ? ecUsers[_random.Next(ecUsers.Count)] : bcUsers[_random.Next(bcUsers.Count)])
                    : (ecUsers.Any() ? ecUsers[_random.Next(ecUsers.Count)] : bcUsers[_random.Next(bcUsers.Count)]);

                var assignedDp = dpProfiles.Any() ? dpProfiles[_random.Next(dpProfiles.Count)] : null;
                var createdAt = today.AddDays(-_random.Next(0, 14)).AddHours(-_random.Next(0, 24));
                var status = statuses[_random.Next(statuses.Length)];

                var delivery = new Delivery
                {
                    Id = Guid.NewGuid(),
                    RequesterId = requestedBy.Id,
                    RequesterType = requestedBy.Role ?? "EC",
                    PickupAddress = $"{_random.Next(1, 500)} Test Street, Area {_random.Next(1, 20)}",
                    PickupLat = 28.6m + (decimal)_random.NextDouble() * 0.2m,
                    PickupLng = 77.2m + (decimal)_random.NextDouble() * 0.2m,
                    PickupContactName = $"{_firstNames[_random.Next(_firstNames.Length)]} {_lastNames[_random.Next(_lastNames.Length)]}",
                    PickupContactPhone = $"98{_random.Next(10000000, 99999999)}",
                    DropAddress = $"{_random.Next(1, 500)} Delivery Lane, Sector {_random.Next(1, 50)}",
                    DropLat = 28.5m + (decimal)_random.NextDouble() * 0.3m,
                    DropLng = 77.1m + (decimal)_random.NextDouble() * 0.3m,
                    DropContactName = $"{_firstNames[_random.Next(_firstNames.Length)]} {_lastNames[_random.Next(_lastNames.Length)]}",
                    DropContactPhone = $"98{_random.Next(10000000, 99999999)}",
                    PackageDescription = "Standard Package",
                    WeightKg = _random.Next(1, 20),
                    PackageType = new[] { "parcel", "food", "document", "fragile" }[_random.Next(4)],
                    DistanceKm = _random.Next(2, 25),
                    Status = status,
                    EstimatedPrice = _random.Next(50, 300),
                    FinalPrice = status == "DELIVERED" ? _random.Next(50, 300) : null,
                    Priority = _random.Next(3) == 0 ? "SCHEDULED" : "ASAP",
                    CreatedAt = createdAt,
                    UpdatedAt = today
                };

                if (assignedDp != null && status != "CREATED")
                {
                    delivery.AssignedDPId = assignedDp.UserId;
                    delivery.AssignedAt = createdAt.AddMinutes(_random.Next(5, 30));
                }

                deliveries.Add(delivery);
            }

            await _context.Deliveries.AddRangeAsync(deliveries, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Seeded {Count} dummy deliveries", count);
            return (true, $"Successfully created {count} dummy deliveries.", count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error seeding deliveries");
            return (false, $"Error seeding deliveries: {ex.Message}", 0);
        }
    }

    public async Task<bool> HasDummyDataAsync(string dataType, CancellationToken cancellationToken = default)
    {
        return dataType.ToLower() switch
        {
            "complaints" => await _context.Complaints.AnyAsync(c => c.ComplaintNumber.StartsWith("CMP-"), cancellationToken),
            "deliverypartners" => await _context.DeliveryPartnerProfiles.AnyAsync(cancellationToken),
            "deliveries" => await _context.Deliveries.AnyAsync(cancellationToken),
            _ => false
        };
    }

    public async Task<(bool Success, string Message)> ClearDummyDataAsync(string dataType, CancellationToken cancellationToken = default)
    {
        try
        {
            // Note: This is a dangerous operation. Only use in development/testing.
            _logger.LogWarning("Clearing dummy data of type: {DataType}", dataType);
            return (true, "Clear operation not implemented for safety. Use database management tools instead.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing dummy data");
            return (false, $"Error clearing dummy data: {ex.Message}");
        }
    }
}
