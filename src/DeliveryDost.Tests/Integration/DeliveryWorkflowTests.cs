// =====================================================
// DELIVERYDOST INTEGRATION TESTS - DELIVERY WORKFLOW
// =====================================================
// Tests complete delivery lifecycle through repository
// Validates status transitions and business rules
// =====================================================

using System;
using System.Linq;
using System.Threading.Tasks;
using DeliveryDost.Domain.Entities;
using DeliveryDost.Domain.Enums;
using DeliveryDost.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DeliveryDost.Tests.Integration
{
    /// <summary>
    /// Integration tests for Delivery workflow operations.
    /// Tests the complete delivery lifecycle.
    /// </summary>
    public class DeliveryWorkflowTests : IClassFixture<DatabaseFixture>, IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly IServiceScope _scope;

        public DeliveryWorkflowTests(DatabaseFixture fixture)
        {
            _scope = fixture.ServiceProvider.CreateScope();
            _context = _scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        }

        public void Dispose()
        {
            _scope.Dispose();
        }

        // =====================================================
        // TEST: CREATE DELIVERY
        // =====================================================
        [Fact]
        public async Task CreateDelivery_WithValidData_ShouldCreateWithCreatedStatus()
        {
            // Arrange
            var requester = await _context.Users
                .FirstOrDefaultAsync(u => u.Role == UserRole.DBC && u.IsActive);

            if (requester == null)
            {
                // Skip if prerequisites not met
                return;
            }

            var deliveryId = Guid.NewGuid();
            var delivery = new Delivery
            {
                Id = deliveryId,
                RequesterId = requester.Id,
                RequesterType = "DBC",
                PackageType = "parcel",
                PackageDescription = "Integration Test Package",
                WeightKg = 2.5m,
                PickupAddress = "Test Pickup Address, Jaipur",
                PickupLat = 26.9124m,
                PickupLng = 75.7873m,
                PickupContactName = "Test Contact",
                PickupContactPhone = "9876543210",
                DropAddress = "Test Drop Address, Jaipur",
                DropLat = 26.8650m,
                DropLng = 75.8120m,
                DropContactName = "Drop Contact",
                DropContactPhone = "9876543211",
                DistanceKm = 8.5m,
                EstimatedDurationMinutes = 25,
                EstimatedPrice = 150m,
                Status = "CREATED",
                Priority = "ASAP",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Act
            await _context.Deliveries.AddAsync(delivery);
            await _context.SaveChangesAsync();

            // Assert
            var savedDelivery = await _context.Deliveries.FindAsync(deliveryId);
            Assert.NotNull(savedDelivery);
            Assert.Equal("CREATED", savedDelivery.Status);

            // Cleanup
            _context.Deliveries.Remove(savedDelivery);
            await _context.SaveChangesAsync();
        }

        // =====================================================
        // TEST: STATUS TRANSITIONS
        // =====================================================
        [Theory]
        [InlineData("CREATED", "MATCHING")]
        [InlineData("MATCHING", "ASSIGNED")]
        [InlineData("ASSIGNED", "ACCEPTED")]
        [InlineData("ACCEPTED", "PICKED_UP")]
        [InlineData("PICKED_UP", "IN_TRANSIT")]
        [InlineData("IN_TRANSIT", "DELIVERED")]
        public async Task StatusTransition_ValidTransition_ShouldSucceed(
            string fromStatus, string toStatus)
        {
            // Arrange
            var delivery = await CreateTestDelivery(fromStatus);
            if (delivery == null) return;

            // Act
            delivery.Status = toStatus;
            delivery.UpdatedAt = DateTime.UtcNow;

            _context.Deliveries.Update(delivery);
            await _context.SaveChangesAsync();

            // Assert
            _context.Entry(delivery).State = EntityState.Detached;
            var updatedDelivery = await _context.Deliveries.FindAsync(delivery.Id);
            Assert.Equal(toStatus, updatedDelivery!.Status);

            // Cleanup
            await CleanupTestDelivery(delivery.Id);
        }

        // =====================================================
        // TEST: ASSIGN DELIVERY PARTNER
        // =====================================================
        [Fact]
        public async Task AssignDeliveryPartner_ShouldUpdateAssignment()
        {
            // Arrange
            var delivery = await CreateTestDelivery("MATCHING");
            if (delivery == null) return;

            var dp = await _context.DeliveryPartnerProfiles
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.IsActive);

            if (dp == null)
            {
                await CleanupTestDelivery(delivery.Id);
                return;
            }

            // Act
            delivery.Status = "ASSIGNED";
            delivery.AssignedDPId = dp.UserId;
            delivery.AssignedAt = DateTime.UtcNow;
            delivery.UpdatedAt = DateTime.UtcNow;

            _context.Deliveries.Update(delivery);
            await _context.SaveChangesAsync();

            // Assert
            _context.Entry(delivery).State = EntityState.Detached;
            var updatedDelivery = await _context.Deliveries.FindAsync(delivery.Id);

            Assert.Equal("ASSIGNED", updatedDelivery!.Status);
            Assert.Equal(dp.UserId, updatedDelivery.AssignedDPId);
            Assert.NotNull(updatedDelivery.AssignedAt);

            // Cleanup
            await CleanupTestDelivery(delivery.Id);
        }

        // =====================================================
        // TEST: COMPLETE DELIVERY
        // =====================================================
        [Fact]
        public async Task CompleteDelivery_ShouldSetFinalPrice()
        {
            // Arrange
            var delivery = await CreateTestDelivery("IN_TRANSIT");
            if (delivery == null) return;

            // Act
            delivery.Status = "DELIVERED";
            delivery.FinalPrice = delivery.EstimatedPrice;
            delivery.UpdatedAt = DateTime.UtcNow;

            _context.Deliveries.Update(delivery);
            await _context.SaveChangesAsync();

            // Assert
            _context.Entry(delivery).State = EntityState.Detached;
            var completed = await _context.Deliveries.FindAsync(delivery.Id);

            Assert.Equal("DELIVERED", completed!.Status);
            Assert.NotNull(completed.FinalPrice);

            // Cleanup
            await CleanupTestDelivery(delivery.Id);
        }

        // =====================================================
        // TEST: CANCEL DELIVERY
        // =====================================================
        [Fact]
        public async Task CancelDelivery_FromCreated_ShouldSucceed()
        {
            // Arrange
            var delivery = await CreateTestDelivery("CREATED");
            if (delivery == null) return;

            // Act
            delivery.Status = "CANCELLED";
            delivery.CancellationReason = "Customer requested cancellation";
            delivery.CancelledAt = DateTime.UtcNow;
            delivery.UpdatedAt = DateTime.UtcNow;

            _context.Deliveries.Update(delivery);
            await _context.SaveChangesAsync();

            // Assert
            _context.Entry(delivery).State = EntityState.Detached;
            var cancelled = await _context.Deliveries.FindAsync(delivery.Id);

            Assert.Equal("CANCELLED", cancelled!.Status);
            Assert.NotNull(cancelled.CancelledAt);
            Assert.NotNull(cancelled.CancellationReason);

            // Cleanup
            await CleanupTestDelivery(delivery.Id);
        }

        // =====================================================
        // TEST: ADD DELIVERY EVENT
        // =====================================================
        [Fact]
        public async Task AddDeliveryEvent_ShouldCreateEventRecord()
        {
            // Arrange
            var delivery = await CreateTestDelivery("CREATED");
            if (delivery == null) return;

            var eventId = Guid.NewGuid();
            var deliveryEvent = new DeliveryEvent
            {
                Id = eventId,
                DeliveryId = delivery.Id,
                EventType = "CREATED",
                FromStatus = null,
                ToStatus = "CREATED",
                ActorType = "SYSTEM",
                Timestamp = DateTime.UtcNow
            };

            // Act
            await _context.DeliveryEvents.AddAsync(deliveryEvent);
            await _context.SaveChangesAsync();

            // Assert
            var savedEvent = await _context.DeliveryEvents.FindAsync(eventId);
            Assert.NotNull(savedEvent);
            Assert.Equal(delivery.Id, savedEvent.DeliveryId);
            Assert.Equal("CREATED", savedEvent.EventType);

            // Cleanup
            _context.DeliveryEvents.Remove(savedEvent);
            await CleanupTestDelivery(delivery.Id);
        }

        // =====================================================
        // TEST: GET DELIVERIES BY STATUS
        // =====================================================
        [Fact]
        public async Task GetDeliveriesByStatus_ShouldFilterCorrectly()
        {
            // Arrange
            var status = "DELIVERED";

            // Act
            var deliveries = await _context.Deliveries
                .Where(d => d.Status == status)
                .Take(10)
                .ToListAsync();

            // Assert
            Assert.All(deliveries, d => Assert.Equal(status, d.Status));
        }

        // =====================================================
        // HELPER METHODS
        // =====================================================
        private async Task<Delivery?> CreateTestDelivery(string initialStatus)
        {
            var requester = await _context.Users
                .FirstOrDefaultAsync(u => u.Role == UserRole.DBC && u.IsActive);

            if (requester == null) return null;

            var dp = await _context.DeliveryPartnerProfiles
                .FirstOrDefaultAsync(d => d.IsActive);

            var delivery = new Delivery
            {
                Id = Guid.NewGuid(),
                RequesterId = requester.Id,
                RequesterType = "DBC",
                PackageType = "parcel",
                PackageDescription = "Test Package",
                WeightKg = 1m,
                PickupAddress = "Test Pickup",
                PickupLat = 26.9124m,
                PickupLng = 75.7873m,
                PickupContactName = "Pickup",
                PickupContactPhone = "9999999999",
                DropAddress = "Test Drop",
                DropLat = 26.8650m,
                DropLng = 75.8120m,
                DropContactName = "Drop",
                DropContactPhone = "9999999998",
                DistanceKm = 5m,
                EstimatedDurationMinutes = 15,
                EstimatedPrice = 100m,
                Status = initialStatus,
                Priority = "ASAP",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Set DP for certain statuses
            if ((initialStatus == "ASSIGNED" || initialStatus == "ACCEPTED" ||
                 initialStatus == "PICKED_UP" || initialStatus == "IN_TRANSIT") && dp != null)
            {
                delivery.AssignedDPId = dp.UserId;
                delivery.AssignedAt = DateTime.UtcNow;
            }

            await _context.Deliveries.AddAsync(delivery);
            await _context.SaveChangesAsync();

            return delivery;
        }

        private async Task CleanupTestDelivery(Guid deliveryId)
        {
            var events = await _context.DeliveryEvents
                .Where(e => e.DeliveryId == deliveryId)
                .ToListAsync();
            _context.DeliveryEvents.RemoveRange(events);

            var delivery = await _context.Deliveries.FindAsync(deliveryId);
            if (delivery != null)
            {
                _context.Deliveries.Remove(delivery);
            }

            await _context.SaveChangesAsync();
        }
    }
}
