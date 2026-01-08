using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DeliveryDost.Application.Services;
using DeliveryDost.Application.DTOs.Dashboard;
using DeliveryDost.Application.DTOs;
using ReportRequest = DeliveryDost.Application.DTOs.Reports.ReportRequest;
using DeliveryDost.Web.ViewModels.Admin;

namespace DeliveryDost.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IDashboardService _dashboardService;
    private readonly IComplaintService _complaintService;
    private readonly ISuperAdminReportService _reportService;
    private readonly INotificationService _notificationService;
    private readonly IWalletService _walletService;
    private readonly IDummyDataSeeder _dummyDataSeeder;
    private readonly ILogger<AdminController> _logger;

    public AdminController(
        IDashboardService dashboardService,
        IComplaintService complaintService,
        ISuperAdminReportService reportService,
        INotificationService notificationService,
        IWalletService walletService,
        IDummyDataSeeder dummyDataSeeder,
        ILogger<AdminController> logger)
    {
        _dashboardService = dashboardService;
        _complaintService = complaintService;
        _reportService = reportService;
        _notificationService = notificationService;
        _walletService = walletService;
        _dummyDataSeeder = dummyDataSeeder;
        _logger = logger;
    }

    private Guid GetUserId() => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
    private string GetUserRole() => User.FindFirst(ClaimTypes.Role)?.Value ?? "";

    [HttpGet]
    public async Task<IActionResult> Users(string? role = null, string? status = null, int page = 1)
    {
        try
        {
            var request = new UserListRequest
            {
                Page = page,
                PageSize = 20,
                Role = role,
                Status = status
            };

            var response = await _dashboardService.GetUsersAsync(request, CancellationToken.None);

            var model = new UsersListViewModel
            {
                Users = response.Items.Select(u => new UserItemViewModel
                {
                    Id = u.Id,
                    Phone = u.Phone ?? "",
                    Name = u.Name ?? u.Phone ?? "Unknown",
                    Role = u.Role ?? "",
                    Status = u.Status?.ToUpper() == "ACTIVE" ? "Active" : "Inactive",
                    CreatedAt = u.CreatedAt
                }).ToList(),
                CurrentPage = response.Page,
                TotalPages = response.TotalPages,
                TotalCount = response.TotalCount,
                RoleFilter = role,
                StatusFilter = status
            };

            ViewData["Title"] = "User Management";
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching users");
            TempData["Error"] = "Failed to load users";
            return View(new UsersListViewModel());
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateUserStatus(Guid userId, string status, string? reason)
    {
        try
        {
            var adminId = GetUserId();
            var request = new UpdateUserStatusRequest
            {
                Status = status,
                Reason = reason
            };

            await _dashboardService.UpdateUserStatusAsync(userId, request, adminId, CancellationToken.None);
            TempData["Success"] = $"User status updated to {status}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user status for {UserId}", userId);
            TempData["Error"] = "Failed to update user status";
        }

        return RedirectToAction(nameof(Users));
    }

    [HttpGet]
    public async Task<IActionResult> KycRequests(string? status = null, int page = 1)
    {
        try
        {
            var request = new KYCListRequest
            {
                Page = page,
                PageSize = 20,
                Status = status
            };

            var response = await _dashboardService.GetKYCRequestsAsync(request, CancellationToken.None);

            var model = new KycRequestsViewModel
            {
                Requests = response.Items.Select(k => new KycRequestItemViewModel
                {
                    Id = k.Id,
                    UserId = k.UserId,
                    UserPhone = k.Phone ?? "Unknown",
                    UserName = k.UserName ?? "Unknown",
                    DocumentType = k.DocumentType ?? "",
                    Status = k.Status ?? "PENDING",
                    SubmittedAt = k.SubmittedAt,
                    ReviewedAt = k.ReviewedAt,
                    RejectionReason = null
                }).ToList(),
                CurrentPage = response.Page,
                TotalPages = response.TotalPages,
                TotalCount = response.TotalCount,
                StatusFilter = status
            };

            ViewData["Title"] = "KYC Requests";
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching KYC requests");
            TempData["Error"] = "Failed to load KYC requests";
            return View(new KycRequestsViewModel());
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveKyc(Guid kycId)
    {
        try
        {
            var adminId = GetUserId();
            var request = new ApproveKYCRequest { Notes = "Approved via web UI" };
            await _dashboardService.ApproveKYCAsync(kycId, request, adminId, CancellationToken.None);
            TempData["Success"] = "KYC request approved successfully";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error approving KYC {KycId}", kycId);
            TempData["Error"] = "Failed to approve KYC request";
        }

        return RedirectToAction(nameof(KycRequests));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectKyc(Guid kycId, string reason)
    {
        try
        {
            var adminId = GetUserId();
            var request = new RejectKYCRequest { Reason = reason };
            await _dashboardService.RejectKYCAsync(kycId, request, adminId, CancellationToken.None);
            TempData["Success"] = "KYC request rejected";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting KYC {KycId}", kycId);
            TempData["Error"] = "Failed to reject KYC request";
        }

        return RedirectToAction(nameof(KycRequests));
    }

    [HttpGet]
    public async Task<IActionResult> Complaints(string? status = null, int page = 1)
    {
        try
        {
            var request = new DeliveryDost.Application.DTOs.Complaint.GetComplaintsRequest
            {
                Page = page,
                PageSize = 20,
                Status = status
            };

            var response = await _complaintService.GetComplaintsAsync(request, null, null, CancellationToken.None);

            var model = new ComplaintsListViewModel
            {
                Complaints = response.Complaints.Select(c => new ComplaintItemViewModel
                {
                    Id = c.Id,
                    TicketNumber = c.ComplaintNumber ?? c.Id.ToString().Substring(0, 8),
                    Category = c.Category ?? "",
                    Priority = c.Severity ?? "LOW",
                    Status = c.Status ?? "OPEN",
                    Description = c.Description ?? "",
                    CreatedAt = c.CreatedAt,
                    CreatedByPhone = c.RaisedByName ?? "Unknown"
                }).ToList(),
                CurrentPage = response.Page,
                TotalPages = response.TotalPages,
                TotalCount = response.TotalCount,
                StatusFilter = status
            };

            ViewData["Title"] = "Complaints Management";
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching complaints");
            TempData["Error"] = "Failed to load complaints";
            return View(new ComplaintsListViewModel());
        }
    }

    [HttpGet]
    public async Task<IActionResult> ComplaintDetails(Guid id)
    {
        try
        {
            var complaint = await _complaintService.GetComplaintAsync(id, CancellationToken.None);
            if (complaint == null)
            {
                TempData["Error"] = "Complaint not found";
                return RedirectToAction(nameof(Complaints));
            }

            ViewData["Title"] = $"Complaint #{complaint.ComplaintNumber}";
            return View(complaint);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching complaint {Id}", id);
            TempData["Error"] = "Failed to load complaint details";
            return RedirectToAction(nameof(Complaints));
        }
    }

    #region Super Admin Reports

    /// <summary>
    /// End Consumer Report - No Aadhaar verification required
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> EndConsumerReport(
        string? searchTerm = null,
        string? status = null,
        int page = 1,
        int pageSize = 20)
    {
        try
        {
            var request = new ReportRequest
            {
                Page = page,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                Status = status
            };

            var response = await _reportService.GetEndConsumerReportAsync(request, CancellationToken.None);

            var model = new EndConsumerReportViewModel
            {
                Items = response.Items.Select(i => new EndConsumerReportItemViewModel
                {
                    Id = i.Id,
                    Name = i.Name,
                    MobileNumber = i.MobileNumber,
                    MobileNumberMasked = i.MobileNumberMasked,
                    EmailId = i.EmailId,
                    EmailIdMasked = i.EmailIdMasked,
                    StateName = i.StateName,
                    DistrictName = i.DistrictName,
                    Pincode = i.Pincode,
                    Address = i.Address,
                    DateOfBirth = i.DateOfBirth,
                    DateOfJoining = i.DateOfJoining,
                    Status = i.Status,
                    LastServiceAccessDate = i.LastServiceAccessDate,
                    TotalDeliveries = i.TotalDeliveries
                }).ToList(),
                TotalCount = response.TotalCount,
                TotalPages = response.TotalPages,
                Page = page,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                Status = status
            };

            ViewData["Title"] = "End Consumer Report";
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating End Consumer report");
            TempData["Error"] = "Failed to load End Consumer report";
            return View(new EndConsumerReportViewModel());
        }
    }

    /// <summary>
    /// Business Consumer Report
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> BusinessConsumerReport(
        string? searchTerm = null,
        string? status = null,
        int page = 1,
        int pageSize = 20)
    {
        try
        {
            var request = new ReportRequest
            {
                Page = page,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                Status = status
            };

            var response = await _reportService.GetBusinessConsumerReportAsync(request, CancellationToken.None);

            var model = new BusinessConsumerReportViewModel
            {
                Items = response.Items.Select(i => new BusinessConsumerReportItemViewModel
                {
                    Id = i.Id,
                    Name = i.Name,
                    BusinessName = i.BusinessName,
                    PersonalPAN = i.PersonalPAN,
                    PersonalPANMasked = i.PersonalPANMasked,
                    PersonalPANVerificationStatus = i.PersonalPANVerificationStatus,
                    BusinessPAN = i.BusinessPAN,
                    BusinessPANMasked = i.BusinessPANMasked,
                    BusinessPANVerificationStatus = i.BusinessPANVerificationStatus,
                    AadhaarNumber = i.AadhaarNumber,
                    AadhaarNumberMasked = i.AadhaarNumberMasked,
                    AadhaarVerificationStatus = i.AadhaarVerificationStatus,
                    MobileNumber = i.MobileNumber,
                    MobileNumberMasked = i.MobileNumberMasked,
                    EmailId = i.EmailId,
                    EmailIdMasked = i.EmailIdMasked,
                    StateName = i.StateName,
                    DistrictName = i.DistrictName,
                    Pincode = i.Pincode,
                    Address = i.Address,
                    DateOfBirth = i.DateOfBirth,
                    DateOfJoining = i.DateOfJoining,
                    NumberOfPickupLocations = i.NumberOfPickupLocations,
                    Status = i.Status,
                    LastServiceAccessDate = i.LastServiceAccessDate,
                    GSTIN = i.GSTIN,
                    BusinessCategory = i.BusinessCategory,
                    SubscriptionPlanName = i.SubscriptionPlanName,
                    SubscriptionExpiry = i.SubscriptionExpiry
                }).ToList(),
                TotalCount = response.TotalCount,
                TotalPages = response.TotalPages,
                Page = page,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                Status = status
            };

            ViewData["Title"] = "Business Consumer Report";
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating Business Consumer report");
            TempData["Error"] = "Failed to load Business Consumer report";
            return View(new BusinessConsumerReportViewModel());
        }
    }

    /// <summary>
    /// Delivery Partner Report
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> DeliveryPartnerReport(
        string? searchTerm = null,
        string? status = null,
        int page = 1,
        int pageSize = 20)
    {
        try
        {
            var request = new ReportRequest
            {
                Page = page,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                Status = status
            };

            var response = await _reportService.GetDeliveryPartnerReportAsync(request, CancellationToken.None);

            var model = new DeliveryPartnerReportViewModel
            {
                Items = response.Items.Select(i => new DeliveryPartnerReportItemViewModel
                {
                    Id = i.Id,
                    Name = i.Name,
                    PersonalPAN = i.PersonalPAN,
                    PersonalPANMasked = i.PersonalPANMasked,
                    PersonalPANVerificationStatus = i.PersonalPANVerificationStatus,
                    AadhaarNumber = i.AadhaarNumber,
                    AadhaarNumberMasked = i.AadhaarNumberMasked,
                    AadhaarVerificationStatus = i.AadhaarVerificationStatus,
                    MobileNumber = i.MobileNumber,
                    MobileNumberMasked = i.MobileNumberMasked,
                    EmailId = i.EmailId,
                    EmailIdMasked = i.EmailIdMasked,
                    StateName = i.StateName,
                    DistrictName = i.DistrictName,
                    Pincode = i.Pincode,
                    Address = i.Address,
                    DateOfBirth = i.DateOfBirth,
                    DateOfJoining = i.DateOfJoining,
                    ServiceAreaDescription = i.ServiceAreaDescription,
                    ServiceAreaRadiusKm = i.ServiceAreaRadiusKm,
                    PerKgRate = i.PerKgRate,
                    PerKmRate = i.PerKmRate,
                    MinCharge = i.MinCharge,
                    Status = i.Status,
                    LastServiceAccessDate = i.LastServiceAccessDate,
                    VehicleType = i.VehicleType,
                    TotalDeliveriesCompleted = i.TotalDeliveriesCompleted,
                    AverageRating = i.AverageRating,
                    DPCMName = i.DPCMName
                }).ToList(),
                TotalCount = response.TotalCount,
                TotalPages = response.TotalPages,
                Page = page,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                Status = status
            };

            ViewData["Title"] = "Delivery Partner Report";
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating Delivery Partner report");
            TempData["Error"] = "Failed to load Delivery Partner report";
            return View(new DeliveryPartnerReportViewModel());
        }
    }

    /// <summary>
    /// DPCM Report
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> DPCMReport(
        string? searchTerm = null,
        string? status = null,
        int page = 1,
        int pageSize = 20)
    {
        try
        {
            var request = new ReportRequest
            {
                Page = page,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                Status = status
            };

            var response = await _reportService.GetDPCMReportAsync(request, CancellationToken.None);

            var model = new DPCMReportViewModel
            {
                Items = response.Items.Select(i => new DPCMReportItemViewModel
                {
                    Id = i.Id,
                    Name = i.Name,
                    BusinessName = i.BusinessName,
                    PersonalPAN = i.PersonalPAN,
                    PersonalPANMasked = i.PersonalPANMasked,
                    PersonalPANVerificationStatus = i.PersonalPANVerificationStatus,
                    BusinessPAN = i.BusinessPAN,
                    BusinessPANMasked = i.BusinessPANMasked,
                    BusinessPANVerificationStatus = i.BusinessPANVerificationStatus,
                    AadhaarNumber = i.AadhaarNumber,
                    AadhaarNumberMasked = i.AadhaarNumberMasked,
                    AadhaarVerificationStatus = i.AadhaarVerificationStatus,
                    MobileNumber = i.MobileNumber,
                    MobileNumberMasked = i.MobileNumberMasked,
                    EmailId = i.EmailId,
                    EmailIdMasked = i.EmailIdMasked,
                    StateName = i.StateName,
                    DistrictName = i.DistrictName,
                    Pincode = i.Pincode,
                    Address = i.Address,
                    DateOfBirth = i.DateOfBirth,
                    DateOfJoining = i.DateOfJoining,
                    NumberOfPickupLocations = i.NumberOfPickupLocations,
                    Status = i.Status,
                    LastServiceAccessDate = i.LastServiceAccessDate,
                    NumberOfBusinessUsersInArea = i.NumberOfBusinessUsersInArea,
                    NumberOfEndUsersInArea = i.NumberOfEndUsersInArea,
                    NumberOfDeliveryPartnersInArea = i.NumberOfDeliveryPartnersInArea,
                    CommissionType = i.CommissionType,
                    CommissionValue = i.CommissionValue,
                    ServiceRegions = i.ServiceRegions,
                    SecurityDeposit = i.SecurityDeposit,
                    AgreementDocumentUrl = i.AgreementDocumentUrl,
                    TotalEarnings = i.TotalEarnings,
                    TotalDeliveriesManaged = i.TotalDeliveriesManaged
                }).ToList(),
                TotalCount = response.TotalCount,
                TotalPages = response.TotalPages,
                Page = page,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                Status = status
            };

            ViewData["Title"] = "DPCM Report";
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating DPCM report");
            TempData["Error"] = "Failed to load DPCM report";
            return View(new DPCMReportViewModel());
        }
    }

    #endregion

    #region Stakeholder Onboarding

    /// <summary>
    /// Stakeholder Onboarding Dashboard - Main page showing stats and quick actions
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> StakeholderOnboarding()
    {
        try
        {
            var stats = await _dashboardService.GetOnboardingStatsAsync(CancellationToken.None);
            var availableDPCMs = await _dashboardService.GetAvailableDPCMsAsync(CancellationToken.None);

            var model = new StakeholderOnboardingViewModel
            {
                Stats = stats,
                AvailableDPCMs = availableDPCMs
            };

            ViewData["Title"] = "Stakeholder Onboarding";
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading stakeholder onboarding page");
            TempData["Error"] = "Failed to load onboarding data";
            return View(new StakeholderOnboardingViewModel());
        }
    }

    /// <summary>
    /// Register a new stakeholder (DPCM, DP, BC, EC)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegisterStakeholder(RegisterStakeholderViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please fill all required fields";
                return RedirectToAction(nameof(StakeholderOnboarding));
            }

            var adminId = GetUserId();
            var request = new RegisterStakeholderRequest
            {
                Phone = model.Phone,
                Role = model.Role,
                FullName = model.FullName,
                Email = model.Email,
                Address = model.Address,
                City = model.City,
                State = model.State,
                Pincode = model.Pincode,
                BusinessName = model.BusinessName,
                BusinessType = model.BusinessType,
                GSTIN = model.GSTIN,
                BusinessPAN = model.BusinessPAN,
                CommissionType = model.CommissionType,
                CommissionValue = model.CommissionValue,
                SecurityDeposit = model.SecurityDeposit,
                ServiceRegions = model.ServiceRegions?.Split(',').Select(s => s.Trim()).ToList(),
                DPCMId = model.DPCMId,
                VehicleType = model.VehicleType,
                VehicleNumber = model.VehicleNumber,
                ServicePincodes = model.ServicePincodes?.Split(',').Select(s => s.Trim()).ToList(),
                SendWelcomeSms = model.SendWelcomeSms,
                AutoCreateWallet = model.AutoCreateWallet,
                SkipKYC = model.SkipKYC,
                Notes = model.Notes
            };

            var result = await _dashboardService.RegisterStakeholderAsync(request, adminId, CancellationToken.None);

            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }

            return RedirectToAction(nameof(StakeholderOnboarding));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registering stakeholder");
            TempData["Error"] = "Failed to register stakeholder";
            return RedirectToAction(nameof(StakeholderOnboarding));
        }
    }

    /// <summary>
    /// Stakeholder List with drill-down
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Stakeholders(
        string? role = null,
        string? status = null,
        string? search = null,
        int page = 1,
        int pageSize = 20)
    {
        try
        {
            var request = new StakeholderListRequest
            {
                Role = role,
                Status = status,
                SearchTerm = search,
                Page = page,
                PageSize = pageSize,
                SortDesc = true
            };

            var response = await _dashboardService.GetStakeholdersAsync(request, CancellationToken.None);

            var model = new StakeholdersListViewModel
            {
                Stakeholders = response.Items,
                TotalCount = response.TotalCount,
                Page = response.Page,
                PageSize = response.PageSize,
                TotalPages = response.TotalPages,
                RoleFilter = role,
                StatusFilter = status,
                SearchTerm = search,
                TotalDPCMs = response.TotalDPCMs,
                TotalDPs = response.TotalDPs,
                TotalBCs = response.TotalBCs,
                TotalECs = response.TotalECs,
                PendingKYC = response.PendingKYC
            };

            ViewData["Title"] = "Stakeholder List";
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching stakeholders");
            TempData["Error"] = "Failed to load stakeholders";
            return View(new StakeholdersListViewModel());
        }
    }

    /// <summary>
    /// Stakeholder Detail View
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> StakeholderDetail(Guid id)
    {
        try
        {
            var detail = await _dashboardService.GetStakeholderDetailAsync(id, CancellationToken.None);
            if (detail == null)
            {
                TempData["Error"] = "Stakeholder not found";
                return RedirectToAction(nameof(Stakeholders));
            }

            ViewData["Title"] = $"Stakeholder - {detail.FullName}";
            return View(detail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching stakeholder detail for {Id}", id);
            TempData["Error"] = "Failed to load stakeholder details";
            return RedirectToAction(nameof(Stakeholders));
        }
    }

    /// <summary>
    /// Get available DPCMs for dropdown (AJAX)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAvailableDPCMs()
    {
        try
        {
            var dpcms = await _dashboardService.GetAvailableDPCMsAsync(CancellationToken.None);
            return Json(dpcms);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching available DPCMs");
            return Json(new List<AvailableDPCMDto>());
        }
    }

    /// <summary>
    /// Bulk activate stakeholders
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> BulkActivateStakeholders([FromBody] List<Guid> ids)
    {
        try
        {
            var adminId = GetUserId();
            var successCount = 0;

            foreach (var id in ids)
            {
                var result = await _dashboardService.UpdateUserStatusAsync(id, new UpdateUserStatusRequest { Status = "ACTIVE" }, adminId, CancellationToken.None);
                if (result) successCount++;
            }

            _logger.LogInformation("Bulk activated {Count} stakeholders by admin {AdminId}", successCount, adminId);
            return Ok(new { success = true, count = successCount });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error bulk activating stakeholders");
            return BadRequest(new { success = false, error = ex.Message });
        }
    }

    /// <summary>
    /// Bulk deactivate stakeholders
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> BulkDeactivateStakeholders([FromBody] List<Guid> ids)
    {
        try
        {
            var adminId = GetUserId();
            var successCount = 0;

            foreach (var id in ids)
            {
                var result = await _dashboardService.UpdateUserStatusAsync(id, new UpdateUserStatusRequest { Status = "INACTIVE" }, adminId, CancellationToken.None);
                if (result) successCount++;
            }

            _logger.LogInformation("Bulk deactivated {Count} stakeholders by admin {AdminId}", successCount, adminId);
            return Ok(new { success = true, count = successCount });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error bulk deactivating stakeholders");
            return BadRequest(new { success = false, error = ex.Message });
        }
    }

    /// <summary>
    /// Export stakeholders to Excel/CSV
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ExportStakeholders(string? role = null, string? status = null, string? search = null)
    {
        try
        {
            var request = new StakeholderListRequest
            {
                Page = 1,
                PageSize = 10000, // Get all
                Role = role,
                Status = status,
                SearchTerm = search
            };

            var response = await _dashboardService.GetStakeholdersAsync(request, CancellationToken.None);

            // Build CSV content
            var csv = new System.Text.StringBuilder();
            csv.AppendLine("ID,Name,Phone,Email,Role,Status,KYC Status,Business Name,Joined Date");

            foreach (var item in response.Items)
            {
                csv.AppendLine($"\"{item.Id}\",\"{item.FullName}\",\"{item.PhoneMasked}\",\"{item.EmailMasked}\",\"{item.Role}\",\"{item.Status}\",\"{item.KYCStatus}\",\"{item.BusinessName}\",\"{item.CreatedAt:yyyy-MM-dd}\"");
            }

            var bytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
            var fileName = $"stakeholders_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            return File(bytes, "text/csv", fileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error exporting stakeholders");
            TempData["Error"] = "Failed to export stakeholders";
            return RedirectToAction(nameof(Stakeholders));
        }
    }

    #endregion

    #region Financial Reports

    /// <summary>
    /// Wallet Report - All user wallets
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> WalletReport(string? role = null, int page = 1, int pageSize = 20)
    {
        try
        {
            // For now, return dummy data - will be replaced with actual service call
            var model = new WalletReportViewModel
            {
                Wallets = GenerateDummyWalletData(),
                CurrentPage = page,
                TotalPages = 5,
                TotalCount = 100,
                RoleFilter = role,
                TotalBalance = 1250000m,
                TotalHoldBalance = 45000m,
                ActiveWallets = 95
            };

            if (!string.IsNullOrEmpty(role))
            {
                model.Wallets = model.Wallets.Where(w => w.UserRole == role).ToList();
            }

            ViewData["Title"] = "Wallet Report";
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating wallet report");
            TempData["Error"] = "Failed to load wallet report";
            return View(new WalletReportViewModel());
        }
    }

    /// <summary>
    /// Payment Report - All payment transactions
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> PaymentReport(
        string? status = null,
        string? type = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        int page = 1,
        int pageSize = 20)
    {
        try
        {
            var model = new PaymentReportViewModel
            {
                Payments = GenerateDummyPaymentData(),
                CurrentPage = page,
                TotalPages = 10,
                TotalCount = 200,
                StatusFilter = status,
                TypeFilter = type,
                FromDate = fromDate,
                ToDate = toDate,
                TotalAmount = 2500000m,
                CompletedCount = 180,
                PendingCount = 15,
                FailedCount = 5
            };

            if (!string.IsNullOrEmpty(status))
            {
                model.Payments = model.Payments.Where(p => p.Status == status).ToList();
            }

            ViewData["Title"] = "Payment Report";
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating payment report");
            TempData["Error"] = "Failed to load payment report";
            return View(new PaymentReportViewModel());
        }
    }

    /// <summary>
    /// Settlement Report - DP/DPCM payouts
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> SettlementReport(
        string? status = null,
        string? beneficiaryType = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        int page = 1,
        int pageSize = 20)
    {
        try
        {
            var model = new SettlementReportViewModel
            {
                Settlements = GenerateDummySettlementData(),
                CurrentPage = page,
                TotalPages = 5,
                TotalCount = 100,
                StatusFilter = status,
                BeneficiaryTypeFilter = beneficiaryType,
                FromDate = fromDate,
                ToDate = toDate,
                TotalGrossAmount = 850000m,
                TotalTdsAmount = 85000m,
                TotalNetAmount = 765000m,
                PendingCount = 12,
                ProcessedCount = 88
            };

            if (!string.IsNullOrEmpty(status))
            {
                model.Settlements = model.Settlements.Where(s => s.Status == status).ToList();
            }

            ViewData["Title"] = "Settlement Report";
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating settlement report");
            TempData["Error"] = "Failed to load settlement report";
            return View(new SettlementReportViewModel());
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProcessSettlement(Guid settlementId)
    {
        try
        {
            // Process settlement - would call actual service
            TempData["Success"] = "Settlement processed successfully";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing settlement {SettlementId}", settlementId);
            TempData["Error"] = "Failed to process settlement";
        }
        return RedirectToAction(nameof(SettlementReport));
    }

    // Dummy data generators for financial reports
    private List<WalletReportItemViewModel> GenerateDummyWalletData()
    {
        var roles = new[] { "EC", "BC", "DP", "DPCM" };
        var random = new Random();
        return Enumerable.Range(1, 20).Select(i => new WalletReportItemViewModel
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            UserName = $"User {i}",
            UserPhone = $"+91 98765 {43210 + i:D5}",
            UserRole = roles[i % 4],
            Balance = random.Next(100, 50000),
            HoldBalance = random.Next(0, 5000),
            TotalCredits = random.Next(10000, 200000),
            TotalDebits = random.Next(5000, 150000),
            LastTransactionDate = DateTime.Now.AddDays(-random.Next(0, 30)),
            LastTransactionType = i % 2 == 0 ? "CREDIT" : "DEBIT",
            IsActive = i % 10 != 0
        }).ToList();
    }

    private List<PaymentReportItemViewModel> GenerateDummyPaymentData()
    {
        var statuses = new[] { "COMPLETED", "COMPLETED", "COMPLETED", "PENDING", "FAILED" };
        var types = new[] { "DELIVERY", "RECHARGE", "SUBSCRIPTION" };
        var methods = new[] { "WALLET", "UPI", "CARD", "NETBANKING" };
        var gateways = new[] { "RAZORPAY", "PHONEPE", "PAYTM" };
        var random = new Random();

        return Enumerable.Range(1, 20).Select(i => new PaymentReportItemViewModel
        {
            Id = Guid.NewGuid(),
            PaymentNumber = $"PAY-{DateTime.Now.AddDays(-i):yyyyMMdd}-{i:D4}",
            UserName = $"Customer {i}",
            UserPhone = $"+91 98765 {43210 + i:D5}",
            UserRole = i % 3 == 0 ? "BC" : "EC",
            Amount = random.Next(50, 5000),
            PlatformFee = random.Next(5, 100),
            Tax = random.Next(10, 200),
            TotalAmount = random.Next(60, 5300),
            PaymentType = types[i % 3],
            PaymentMethod = methods[i % 4],
            Gateway = gateways[i % 3],
            Status = statuses[i % 5],
            FailureReason = statuses[i % 5] == "FAILED" ? "Insufficient funds" : null,
            GatewayReference = $"pay_{Guid.NewGuid().ToString().Substring(0, 8)}",
            CreatedAt = DateTime.Now.AddDays(-random.Next(0, 30)),
            CompletedAt = statuses[i % 5] == "COMPLETED" ? DateTime.Now.AddDays(-random.Next(0, 30)) : null
        }).ToList();
    }

    private List<SettlementReportItemViewModel> GenerateDummySettlementData()
    {
        var statuses = new[] { "COMPLETED", "COMPLETED", "COMPLETED", "PENDING", "PROCESSING" };
        var types = new[] { "DP", "DPCM" };
        var random = new Random();

        return Enumerable.Range(1, 20).Select(i => new SettlementReportItemViewModel
        {
            Id = Guid.NewGuid(),
            SettlementNumber = $"STL-{DateTime.Now.AddDays(-i):yyyyMMdd}-{i:D4}",
            BeneficiaryName = $"Partner {i}",
            BeneficiaryPhone = $"+91 98765 {43210 + i:D5}",
            BeneficiaryType = types[i % 2],
            GrossAmount = random.Next(5000, 50000),
            TdsAmount = random.Next(500, 5000),
            NetAmount = random.Next(4500, 45000),
            PayoutMethod = i % 3 == 0 ? "UPI" : "BANK_TRANSFER",
            BankAccountMasked = $"XXXX XXXX {1234 + i}",
            BankIfsc = $"HDFC000{i:D4}",
            Status = statuses[i % 5],
            PayoutReference = statuses[i % 5] == "COMPLETED" ? $"UTR{random.Next(100000000, 999999999)}" : null,
            RequestedAt = DateTime.Now.AddDays(-random.Next(1, 30)),
            ProcessedAt = statuses[i % 5] == "COMPLETED" ? DateTime.Now.AddDays(-random.Next(0, 5)) : null,
            ItemCount = random.Next(1, 20)
        }).ToList();
    }

    /// <summary>
    /// Revenue Dashboard - Platform revenue analytics
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> RevenueDashboard()
    {
        try
        {
            var model = GenerateDummyRevenueData();
            ViewData["Title"] = "Revenue Dashboard";
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading revenue dashboard");
            TempData["Error"] = "Failed to load revenue dashboard";
            return View(new RevenueDashboardViewModel());
        }
    }

    private RevenueDashboardViewModel GenerateDummyRevenueData()
    {
        var random = new Random();
        var today = DateTime.Today;

        return new RevenueDashboardViewModel
        {
            TotalRevenue = 4567890m,
            TotalRevenueToday = 45678m,
            TotalRevenueThisWeek = 234567m,
            TotalRevenueThisMonth = 987654m,
            PlatformCommission = 456789m,
            DPCMCommission = 234567m,
            TaxCollected = 89012m,
            TotalDeliveries = 12345,
            DeliveriesToday = 156,
            AverageOrderValue = 370m,

            DailyRevenue = Enumerable.Range(0, 30).Select(i => new RevenueTrendItem
            {
                Date = today.AddDays(-29 + i),
                Revenue = random.Next(20000, 60000),
                Deliveries = random.Next(100, 300)
            }).ToList(),

            RevenueByPaymentMethod = new Dictionary<string, decimal>
            {
                ["WALLET"] = 1234567m,
                ["UPI"] = 987654m,
                ["CARD"] = 456789m,
                ["NETBANKING"] = 234567m,
                ["COD"] = 654313m
            },

            RevenueByUserType = new Dictionary<string, decimal>
            {
                ["EC"] = 2345678m,
                ["BC"] = 1567890m,
                ["DBC"] = 654322m
            },

            TopDPCMs = Enumerable.Range(1, 5).Select(i => new TopDPCMRevenue
            {
                Id = Guid.NewGuid(),
                Name = $"DPCM Partner {i}",
                Phone = $"+91 98765 4321{i}",
                TotalRevenue = random.Next(50000, 200000),
                TotalDeliveries = random.Next(200, 1000),
                Commission = random.Next(5000, 20000)
            }).OrderByDescending(d => d.TotalRevenue).ToList(),

            RecentTransactions = Enumerable.Range(1, 10).Select(i => new RecentTransaction
            {
                Id = Guid.NewGuid(),
                TransactionNumber = $"TXN-{DateTime.Now:yyyyMMdd}-{i:D4}",
                Type = new[] { "DELIVERY", "RECHARGE", "SUBSCRIPTION" }[i % 3],
                Amount = random.Next(50, 2000),
                UserName = $"User {i}",
                UserRole = new[] { "EC", "BC", "DP" }[i % 3],
                CreatedAt = DateTime.Now.AddMinutes(-random.Next(1, 1440)),
                Status = new[] { "COMPLETED", "COMPLETED", "PENDING", "COMPLETED", "FAILED" }[i % 5]
            }).ToList()
        };
    }

    #endregion

    #region Notification Management

    /// <summary>
    /// Notification Management - List all notifications
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Notifications(
        string? status = null,
        string? type = null,
        string? audience = null,
        int page = 1,
        int pageSize = 20)
    {
        try
        {
            var newsList = await _notificationService.GetNewsListAsync(
                targetAudience: audience,
                category: type,
                isPublished: status == "PUBLISHED" ? true : (status == "DRAFT" ? false : null),
                page: page,
                pageSize: pageSize);

            var model = new NotificationListViewModel
            {
                Notifications = newsList.Data?.Select(n => new NotificationItemViewModel
                {
                    Id = n.Id,
                    Title = n.Title,
                    Content = "", // Content not available in list view
                    ImageUrl = null, // ImageUrl not available in list view
                    Type = n.Category ?? "GENERAL",
                    TargetAudience = n.TargetAudience ?? "ALL",
                    Priority = n.Priority,
                    IsPinned = n.IsPinned,
                    ValidFrom = null, // PublishAt not available in list view
                    ValidUntil = null, // ExpiresAt not available in list view
                    IsPublished = n.IsPublished,
                    ViewCount = n.ViewCount,
                    CreatedByName = "Admin",
                    CreatedAt = n.CreatedAt
                }).ToList() ?? new List<NotificationItemViewModel>(),
                CurrentPage = page,
                TotalPages = (newsList.Data?.Count ?? 0) / pageSize + 1,
                TotalCount = newsList.Data?.Count ?? 0,
                StatusFilter = status,
                TypeFilter = type,
                AudienceFilter = audience
            };

            // Calculate summary
            model.TotalPublished = model.Notifications.Count(n => n.IsPublished);
            model.TotalDraft = model.Notifications.Count(n => !n.IsPublished);
            model.TotalExpired = model.Notifications.Count(n => n.ValidUntil.HasValue && n.ValidUntil.Value < DateTime.UtcNow);
            model.TotalViews = model.Notifications.Sum(n => n.ViewCount);

            ViewData["Title"] = "Notification Management";
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching notifications");
            TempData["Error"] = "Failed to load notifications";
            return View(new NotificationListViewModel());
        }
    }

    /// <summary>
    /// Create Notification - Form
    /// </summary>
    [HttpGet]
    public IActionResult CreateNotification()
    {
        ViewData["Title"] = "Create Notification";
        return View(new CreateNotificationViewModel
        {
            ValidFrom = DateTime.Now,
            ValidUntil = DateTime.Now.AddDays(30)
        });
    }

    /// <summary>
    /// Create Notification - Post
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateNotification(CreateNotificationViewModel model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var adminId = GetUserId();
            var request = new CreateNewsRequest
            {
                Title = model.Title,
                Content = model.Content,
                ImageUrl = model.ImageUrl,
                TargetAudience = model.TargetAudience,
                Category = model.Type,
                Priority = model.Priority,
                IsPinned = model.IsPinned,
                PublishAt = model.ValidFrom,
                ExpiresAt = model.ValidUntil,
                PublishImmediately = model.PublishImmediately
            };

            var result = await _notificationService.CreateNewsAsync(request, adminId);

            if (result.IsSuccess)
            {
                TempData["Success"] = "Notification created successfully";
                return RedirectToAction(nameof(Notifications));
            }
            else
            {
                TempData["Error"] = result.ErrorMessage ?? "Failed to create notification";
                return View(model);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating notification");
            TempData["Error"] = "Failed to create notification";
            return View(model);
        }
    }

    /// <summary>
    /// Publish Notification
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PublishNotification(Guid id)
    {
        try
        {
            var result = await _notificationService.PublishNewsAsync(id);
            if (result.IsSuccess)
            {
                TempData["Success"] = "Notification published successfully";
            }
            else
            {
                TempData["Error"] = result.ErrorMessage ?? "Failed to publish notification";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error publishing notification {Id}", id);
            TempData["Error"] = "Failed to publish notification";
        }
        return RedirectToAction(nameof(Notifications));
    }

    /// <summary>
    /// Unpublish Notification
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UnpublishNotification(Guid id)
    {
        try
        {
            var result = await _notificationService.UnpublishNewsAsync(id);
            if (result.IsSuccess)
            {
                TempData["Success"] = "Notification unpublished successfully";
            }
            else
            {
                TempData["Error"] = result.ErrorMessage ?? "Failed to unpublish notification";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error unpublishing notification {Id}", id);
            TempData["Error"] = "Failed to unpublish notification";
        }
        return RedirectToAction(nameof(Notifications));
    }

    /// <summary>
    /// Delete Notification
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteNotification(Guid id)
    {
        try
        {
            var result = await _notificationService.DeleteNewsAsync(id);
            if (result.IsSuccess)
            {
                TempData["Success"] = "Notification deleted successfully";
            }
            else
            {
                TempData["Error"] = result.ErrorMessage ?? "Failed to delete notification";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting notification {Id}", id);
            TempData["Error"] = "Failed to delete notification";
        }
        return RedirectToAction(nameof(Notifications));
    }

    /// <summary>
    /// Notification Analytics
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> NotificationAnalytics()
    {
        try
        {
            var stats = await _notificationService.GetNotificationStatsAsync();

            var model = new NotificationAnalyticsViewModel
            {
                TotalSent = stats.Data?.TotalNotificationsSent ?? 0,
                TotalViews = stats.Data?.TotalDelivered ?? 0,
                ViewRate = stats.Data?.TotalNotificationsSent > 0
                    ? (decimal)stats.Data.TotalDelivered / stats.Data.TotalNotificationsSent * 100
                    : 0,
                ByType = new Dictionary<string, int>
                {
                    ["GENERAL"] = 25,
                    ["UPDATE"] = 15,
                    ["PROMOTION"] = 30,
                    ["ALERT"] = 10,
                    ["POLICY"] = 5
                },
                ByAudience = new Dictionary<string, int>
                {
                    ["ALL"] = 20,
                    ["DP"] = 25,
                    ["EC"] = 30,
                    ["BC"] = 15,
                    ["DPCM"] = 10
                }
            };

            ViewData["Title"] = "Notification Analytics";
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching notification analytics");
            TempData["Error"] = "Failed to load notification analytics";
            return View(new NotificationAnalyticsViewModel());
        }
    }

    #endregion

    #region Dummy Data Seeding

    /// <summary>
    /// Seed Complaints Dummy Data
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SeedComplaints(int count = 10)
    {
        try
        {
            var result = await _dummyDataSeeder.SeedComplaintsAsync(count);
            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error seeding complaints");
            TempData["Error"] = "Failed to seed complaints data";
        }
        return RedirectToAction(nameof(Complaints));
    }

    /// <summary>
    /// Seed Delivery Partners Dummy Data
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SeedDeliveryPartners(int count = 15)
    {
        try
        {
            var result = await _dummyDataSeeder.SeedDeliveryPartnersAsync(count);
            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error seeding delivery partners");
            TempData["Error"] = "Failed to seed delivery partners data";
        }
        return RedirectToAction(nameof(Stakeholders));
    }

    /// <summary>
    /// Seed Deliveries Dummy Data
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SeedDeliveries(int count = 8)
    {
        try
        {
            var result = await _dummyDataSeeder.SeedDeliveriesAsync(count);
            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error seeding deliveries");
            TempData["Error"] = "Failed to seed deliveries data";
        }
        return RedirectToAction(nameof(Index));
    }

    #endregion
}
