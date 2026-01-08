using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DeliveryDost.Application.DTOs.Registration;
using DeliveryDost.Application.Services;
using DeliveryDost.Domain.Entities;
using DeliveryDost.Infrastructure.Data;
using DeliveryDost.Infrastructure.Services;
using DeliveryDost.Web.ViewModels.Dpcm;

namespace DeliveryDost.Web.Controllers;

[Authorize(Roles = "DPCM")]
public class DpcmController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IPANVerificationService _panService;
    private readonly IBankVerificationService _bankService;
    private readonly IDuplicateDetectionService _duplicateDetection;
    private readonly IDashboardService _dashboardService;
    private readonly IDummyDataSeeder _dummyDataSeeder;
    private readonly ILogger<DpcmController> _logger;
    private readonly Random _random = new();

    public DpcmController(
        ApplicationDbContext context,
        IPANVerificationService panService,
        IBankVerificationService bankService,
        IDuplicateDetectionService duplicateDetection,
        IDashboardService dashboardService,
        IDummyDataSeeder dummyDataSeeder,
        ILogger<DpcmController> logger)
    {
        _context = context;
        _panService = panService;
        _bankService = bankService;
        _duplicateDetection = duplicateDetection;
        _dashboardService = dashboardService;
        _dummyDataSeeder = dummyDataSeeder;
        _logger = logger;
    }

    private Guid GetUserId() => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
    private bool IsProfileComplete() => User.FindFirst("ProfileComplete")?.Value == "True";

    /// <summary>
    /// DPCM Registration - simpler than DP (3 steps)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Register()
    {
        if (IsProfileComplete())
        {
            return RedirectToAction("Index", "Dashboard");
        }

        var model = new DpcmRegistrationViewModel
        {
            CurrentStep = 1
        };

        LoadFromSession(model);

        ViewData["Title"] = "DPCM Registration";
        return View(model);
    }

    /// <summary>
    /// Step 1: Save Personal Info
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SavePersonalInfo(DpcmRegistrationViewModel model)
    {
        // Load existing session data first
        LoadFromSession(model);

        ModelState.Clear();
        if (!TryValidateModel(model.PersonalInfo, nameof(model.PersonalInfo)))
        {
            model.CurrentStep = 1;
            return View("Register", model);
        }

        // Validate age (must be 18+)
        if (model.PersonalInfo.DOB.HasValue)
        {
            var age = DateTime.Today.Year - model.PersonalInfo.DOB.Value.Year;
            if (model.PersonalInfo.DOB.Value > DateTime.Today.AddYears(-age)) age--;

            if (age < 18)
            {
                ModelState.AddModelError("PersonalInfo.DOB", "You must be at least 18 years old");
                model.CurrentStep = 1;
                return View("Register", model);
            }
        }

        SaveToSession(model);
        model.CurrentStep = 2;
        return View("Register", model);
    }

    /// <summary>
    /// Step 2: Save Bank Details
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveBankDetails(DpcmRegistrationViewModel model)
    {
        LoadFromSession(model);

        ModelState.Clear();
        if (!TryValidateModel(model.BankDetails, nameof(model.BankDetails)))
        {
            model.CurrentStep = 2;
            return View("Register", model);
        }

        var userId = GetUserId();

        try
        {
            var bankResult = await _bankService.VerifyBankAccountAsync(
                userId,
                model.BankDetails.AccountNumber,
                model.BankDetails.IFSCCode,
                model.BankDetails.AccountHolderName,
                "PENNY_DROP",
                CancellationToken.None);

            if (bankResult.IsSuccess)
            {
                TempData["Success"] = "Bank verification initiated";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bank verification failed for DPCM {UserId}", userId);
            TempData["Warning"] = "Bank verification will be processed later";
        }

        SaveToSession(model);
        model.CurrentStep = 3;
        return View("Register", model);
    }

    /// <summary>
    /// Step 3: Save KYC and Complete Registration
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteRegistration(DpcmRegistrationViewModel model)
    {
        LoadFromSession(model);

        ModelState.Clear();
        if (!TryValidateModel(model.KycDocuments, nameof(model.KycDocuments)))
        {
            model.CurrentStep = 3;
            return View("Register", model);
        }

        var userId = GetUserId();

        try
        {
            // Check duplicate PAN using CheckDuplicatesAsync
            var duplicateCheck = await _duplicateDetection.CheckDuplicatesAsync(
                phone: null,
                aadhaarHash: null,
                pan: model.KycDocuments.PAN,
                bankAccountHash: null,
                CancellationToken.None);

            if (duplicateCheck.IsDuplicate)
            {
                ModelState.AddModelError("KycDocuments.PAN", "This PAN is already registered");
                model.CurrentStep = 3;
                return View("Register", model);
            }

            // Verify PAN
            await _panService.VerifyPANAsync(
                userId,
                model.KycDocuments.PAN,
                CancellationToken.None);

            // Create or update DPCM profile
            var existingProfile = await _context.DPCManagers
                .FirstOrDefaultAsync(d => d.UserId == userId);

            if (existingProfile == null)
            {
                // Create new DPCM profile
                var dpcmProfile = new DPCManager
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    ContactPersonName = model.PersonalInfo.FullName ?? "",
                    OrganizationName = model.PersonalInfo.FullName ?? "", // Use name as organization for now
                    PAN = model.KycDocuments.PAN ?? "",
                    ServiceRegions = JsonSerializer.Serialize(new[] { model.PersonalInfo.City }),
                    BankAccountEncrypted = JsonSerializer.Serialize(new
                    {
                        AccountHolderName = model.BankDetails.AccountHolderName,
                        AccountNumber = model.BankDetails.AccountNumber,
                        IFSCCode = model.BankDetails.IFSCCode,
                        BankName = model.BankDetails.BankName,
                        BranchName = model.BankDetails.BranchName
                    }),
                    CommissionType = "PERCENTAGE",
                    CommissionValue = 5, // Default 5% commission
                    IsActive = true,
                    ActivatedAt = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.DPCManagers.Add(dpcmProfile);
            }
            else
            {
                // Update existing profile
                existingProfile.ContactPersonName = model.PersonalInfo.FullName ?? "";
                existingProfile.PAN = model.KycDocuments.PAN ?? "";
                existingProfile.UpdatedAt = DateTime.UtcNow;
            }

            // Update user email if provided
            var user = await _context.Users.FindAsync(userId);
            if (user != null && !string.IsNullOrEmpty(model.PersonalInfo.Email))
            {
                user.Email = model.PersonalInfo.Email;
            }

            // Create wallet if not exists
            var existingWallet = await _context.Wallets.FirstOrDefaultAsync(w => w.UserId == userId);
            if (existingWallet == null)
            {
                var wallet = new Wallet
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Balance = 0,
                    HoldBalance = 0,
                    Currency = "INR",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.Wallets.Add(wallet);
            }

            await _context.SaveChangesAsync();

            ClearSession();

            _logger.LogInformation("DPCM registration completed for user {UserId}", userId);

            TempData["Success"] = "Registration completed! Your account is being verified.";
            return RedirectToAction("Dashboard");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DPCM registration failed for user {UserId}", userId);
            ModelState.AddModelError("", "Registration failed. Please try again.");
            model.CurrentStep = 3;
            return View("Register", model);
        }
    }

    /// <summary>
    /// Navigate to a specific step (GET for back links)
    /// </summary>
    [HttpGet]
    public IActionResult GoToStep(int step)
    {
        var model = new DpcmRegistrationViewModel();
        LoadFromSession(model);
        model.CurrentStep = Math.Max(1, Math.Min(step, model.TotalSteps));
        return View("Register", model);
    }

    /// <summary>
    /// Navigate to previous step (POST for form submissions)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult GoToStep(DpcmRegistrationViewModel model, int step)
    {
        LoadFromSession(model);
        SaveToSession(model);
        model.CurrentStep = Math.Max(1, Math.Min(step, model.TotalSteps));
        return View("Register", model);
    }

    /// <summary>
    /// DPCM Dashboard - Overview of managed DPs with charts
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var userId = GetUserId();

        try
        {
            // Fetch actual data from database service
            var dashboardData = await _dashboardService.GetDPCMDashboardAsync(userId, CancellationToken.None);

            var model = new DpcmDashboardExtendedViewModel
            {
                UserId = userId,
                FullName = User.FindFirst(ClaimTypes.Name)?.Value ?? "Channel Manager",
                ReferralCode = $"DPCM{userId.ToString().Substring(0, 8).ToUpper()}",
                TotalDPs = dashboardData.Stats.TotalManagedDPs,
                ActiveDPs = dashboardData.Stats.ActiveDPs,
                PendingKYC = dashboardData.Stats.PendingOnboarding,
                TotalCommission = dashboardData.Earnings.TotalEarnings,
                MonthlyCommission = dashboardData.Earnings.EarningsThisMonth,
                OnlineNow = dashboardData.ManagedDPs.Count(d => d.IsOnline),
                TotalDeliveriesThisMonth = dashboardData.ManagedDPs.Sum(d => d.TotalDeliveries),
                AverageRating = dashboardData.ManagedDPs.Any() ? dashboardData.ManagedDPs.Average(d => d.Rating) : 0,
                RecentDPs = dashboardData.ManagedDPs.Take(5).Select(dp => new DPSummaryItem
                {
                    Id = dp.DPId,
                    Name = dp.Name,
                    Phone = dp.Phone,
                    Status = dp.Status,
                    IsActive = dp.Status == "ACTIVE",
                    IsOnline = dp.IsOnline,
                    KycStatus = dp.Status == "ACTIVE" ? "VERIFIED" : "PENDING",
                    JoinedAt = dp.LastActive ?? DateTime.UtcNow,
                    DeliveriesCompleted = dp.TotalDeliveries,
                    TotalDeliveries = dp.TotalDeliveries,
                    Rating = dp.Rating,
                    TotalEarnings = 0
                }).ToList(),
                PendingActions = dashboardData.PendingActions.Select(pa => new PendingActionItem
                {
                    Type = pa.ActionType,
                    Description = pa.Description,
                    ActionUrl = "#",
                    CreatedAt = pa.DueDate
                }).ToList(),
                // Generate chart data
                CommissionTrend = GenerateCommissionTrend(),
                OnboardingTrend = GenerateOnboardingTrend(),
                TopPerformers = dashboardData.ManagedDPs
                    .OrderByDescending(d => d.TotalDeliveries)
                    .Take(5)
                    .Select(d => new TopPerformerItem
                    {
                        DPId = d.DPId,
                        Name = d.Name,
                        DeliveriesCompleted = d.TotalDeliveries,
                        Rating = d.Rating,
                        Earnings = d.TotalDeliveries * 50 // Estimated
                    }).ToList()
            };

            ViewData["Title"] = "DPCM Dashboard";
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching DPCM dashboard for user {UserId}", userId);

            // Return empty dashboard on error
            var model = new DpcmDashboardExtendedViewModel
            {
                UserId = userId,
                FullName = "Channel Manager",
                ReferralCode = $"DPCM{userId.ToString().Substring(0, 8).ToUpper()}",
                TotalDPs = 0,
                ActiveDPs = 0,
                PendingKYC = 0,
                TotalCommission = 0,
                MonthlyCommission = 0,
                OnlineNow = 0,
                TotalDeliveriesThisMonth = 0,
                AverageRating = 0,
                RecentDPs = new List<DPSummaryItem>(),
                PendingActions = new List<PendingActionItem>(),
                CommissionTrend = GenerateCommissionTrend(),
                OnboardingTrend = GenerateOnboardingTrend(),
                TopPerformers = new List<TopPerformerItem>()
            };

            TempData["Error"] = "Unable to load dashboard data. Please try again.";
            ViewData["Title"] = "DPCM Dashboard";
            return View(model);
        }
    }

    private List<CommissionTrendItem> GenerateCommissionTrend()
    {
        var trend = new List<CommissionTrendItem>();
        for (int i = 5; i >= 0; i--)
        {
            var date = DateTime.Now.AddMonths(-i);
            trend.Add(new CommissionTrendItem
            {
                Month = date.ToString("MMM"),
                Amount = _random.Next(5000, 25000)
            });
        }
        return trend;
    }

    private List<DPOnboardingTrendItem> GenerateOnboardingTrend()
    {
        var trend = new List<DPOnboardingTrendItem>();
        var totalActive = 0;
        for (int i = 5; i >= 0; i--)
        {
            var date = DateTime.Now.AddMonths(-i);
            var newDPs = _random.Next(1, 5);
            totalActive += newDPs;
            trend.Add(new DPOnboardingTrendItem
            {
                Month = date.ToString("MMM"),
                NewDPs = newDPs,
                ActiveDPs = totalActive
            });
        }
        return trend;
    }

    /// <summary>
    /// View all DPs under this DPCM
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> MyDPs(string? status = null, int page = 1)
    {
        var userId = GetUserId();

        try
        {
            // Fetch DPs from database service
            var request = new DeliveryDost.Application.DTOs.Dashboard.DPCMPartnersRequest
            {
                Status = status,
                Page = page,
                PageSize = 20
            };

            var response = await _dashboardService.GetDPCMPartnersAsync(userId, request, CancellationToken.None);

            var dpList = response.Items.Select(dp => new DPSummaryItem
            {
                Id = dp.Id,
                Name = dp.Name,
                Phone = dp.Phone,
                Status = dp.Status,
                IsActive = dp.Status == "ACTIVE",
                IsOnline = dp.IsOnline,
                KycStatus = dp.KYCStatus,
                JoinedAt = dp.CreatedAt,
                DeliveriesCompleted = dp.TotalDeliveries,
                TotalDeliveries = dp.TotalDeliveries,
                Rating = dp.Rating,
                TotalEarnings = dp.Earnings
            }).ToList();

            ViewData["Title"] = "My Delivery Partners";
            ViewData["CurrentStatus"] = status;
            ViewData["CurrentPage"] = page;
            ViewData["TotalPages"] = (int)Math.Ceiling((double)response.TotalCount / response.PageSize);
            ViewData["TotalCount"] = response.TotalCount;

            return View(dpList);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching DPs for DPCM {UserId}", userId);
            TempData["Error"] = "Unable to load delivery partners. Please try again.";
            ViewData["Title"] = "My Delivery Partners";
            return View(new List<DPSummaryItem>());
        }
    }

    /// <summary>
    /// Update DP status (activate/deactivate)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateDPStatus(Guid dpId, bool isActive)
    {
        var userId = GetUserId();

        try
        {
            var result = await _dashboardService.UpdateDPStatusByDPCMAsync(userId, dpId, isActive, CancellationToken.None);

            if (result)
            {
                TempData["Success"] = isActive ? "Delivery Partner activated successfully" : "Delivery Partner deactivated successfully";
            }
            else
            {
                TempData["Error"] = "Unable to update status. You can only manage DPs recruited by you.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating DP {DPId} status by DPCM {UserId}", dpId, userId);
            TempData["Error"] = "An error occurred while updating status.";
        }

        return RedirectToAction(nameof(MyDPs));
    }

    #region Financial Reports

    /// <summary>
    /// DPCM Commission Wallet
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Wallet()
    {
        var userId = GetUserId();

        try
        {
            var wallet = await _context.Wallets.FirstOrDefaultAsync(w => w.UserId == userId);
            var dpcm = await _context.DPCManagers.FirstOrDefaultAsync(d => d.UserId == userId);

            // Get bank details from DPCM profile
            string bankAccount = "", bankIFSC = "", bankName = "";
            if (dpcm != null && !string.IsNullOrEmpty(dpcm.BankAccountEncrypted))
            {
                try
                {
                    var bankDetails = JsonSerializer.Deserialize<Dictionary<string, string>>(dpcm.BankAccountEncrypted);
                    bankAccount = bankDetails?.GetValueOrDefault("AccountNumber") ?? "";
                    bankIFSC = bankDetails?.GetValueOrDefault("IFSCCode") ?? "";
                    bankName = bankDetails?.GetValueOrDefault("BankName") ?? "";
                }
                catch { /* Ignore deserialization errors */ }
            }

            var model = new DpcmWalletViewModel
            {
                WalletId = wallet?.Id ?? Guid.Empty,
                CurrentBalance = wallet?.Balance ?? 0,
                HoldBalance = wallet?.HoldBalance ?? 0,
                TotalWithdrawn = 0, // Would come from transactions sum
                TotalEarned = (wallet?.Balance ?? 0) + 15000, // Dummy for demo
                BankAccountNumber = bankAccount,
                BankIFSC = bankIFSC,
                BankName = bankName,
                RecentTransactions = GenerateDummyTransactions(),
                PendingWithdrawals = new List<DpcmWithdrawalRequest>()
            };

            ViewData["Title"] = "Commission Wallet";
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading wallet for DPCM {UserId}", userId);
            TempData["Error"] = "Unable to load wallet data.";
            return View(new DpcmWalletViewModel());
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestWithdrawal(decimal amount)
    {
        var userId = GetUserId();
        // In production, this would create a withdrawal request
        TempData["Success"] = $"Withdrawal request for ₹{amount:N2} submitted successfully.";
        return RedirectToAction(nameof(Wallet));
    }

    /// <summary>
    /// Commission Report
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> CommissionReport(DateTime? fromDate = null, DateTime? toDate = null)
    {
        var userId = GetUserId();

        try
        {
            var dpcm = await _context.DPCManagers
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.UserId == userId);

            // Get managed DPs and their delivery stats
            var managedDPs = await _context.DeliveryPartnerProfiles
                .Include(d => d.User)
                .Where(d => d.DPCMId == dpcm!.Id)
                .ToListAsync();

            var model = new DpcmCommissionReportViewModel
            {
                DPCMId = dpcm?.Id ?? Guid.Empty,
                DPCMName = dpcm?.ContactPersonName ?? "Channel Manager",
                TotalCommissionEarned = _random.Next(50000, 200000),
                CommissionThisMonth = _random.Next(5000, 25000),
                CommissionLastMonth = _random.Next(5000, 25000),
                PendingSettlement = _random.Next(1000, 5000),
                CommissionRate = dpcm?.CommissionValue ?? 5,
                FromDate = fromDate ?? DateTime.Now.AddMonths(-1),
                ToDate = toDate ?? DateTime.Now,
                CommissionByDP = managedDPs.Select(dp => new DPCommissionItem
                {
                    DPId = dp.UserId,
                    DPName = dp.FullName ?? "Unknown",
                    DPPhone = dp.User?.Phone ?? "",
                    DeliveriesCompleted = _random.Next(10, 100),
                    DeliveryRevenue = _random.Next(5000, 30000),
                    CommissionEarned = _random.Next(250, 1500),
                    CommissionRate = dpcm?.CommissionValue ?? 5
                }).ToList(),
                MonthlyTrend = GenerateCommissionTrend()
            };

            ViewData["Title"] = "Commission Report";
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading commission report for DPCM {UserId}", userId);
            TempData["Error"] = "Unable to load commission report.";
            return View(new DpcmCommissionReportViewModel { MonthlyTrend = GenerateCommissionTrend() });
        }
    }

    /// <summary>
    /// Settlement Report
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> SettlementReport(DateTime? fromDate = null, DateTime? toDate = null, string? status = null)
    {
        var userId = GetUserId();

        var model = new DpcmSettlementReportViewModel
        {
            DPCMId = userId,
            TotalSettled = _random.Next(100000, 500000),
            PendingSettlement = _random.Next(5000, 20000),
            NextSettlementAmount = _random.Next(5000, 15000),
            NextSettlementDate = DateTime.Now.AddDays(7 - (int)DateTime.Now.DayOfWeek),
            FromDate = fromDate,
            ToDate = toDate,
            Status = status,
            Settlements = GenerateDummySettlements(status)
        };

        ViewData["Title"] = "Settlement Report";
        return View(model);
    }

    private List<DpcmSettlementItem> GenerateDummySettlements(string? statusFilter)
    {
        var settlements = new List<DpcmSettlementItem>();
        var statuses = new[] { "COMPLETED", "COMPLETED", "COMPLETED", "PROCESSING", "PENDING" };

        for (int i = 0; i < 10; i++)
        {
            var periodEnd = DateTime.Now.AddDays(-7 * i);
            var periodStart = periodEnd.AddDays(-7);
            var status = statuses[_random.Next(statuses.Length)];

            if (!string.IsNullOrEmpty(statusFilter) && status != statusFilter)
                continue;

            settlements.Add(new DpcmSettlementItem
            {
                SettlementId = Guid.NewGuid(),
                SettlementNumber = $"STL-{periodEnd:yyyyMMdd}-{(1000 + i):D4}",
                Amount = _random.Next(5000, 25000),
                Status = status,
                BankAccount = "XXXX1234",
                UTR = status == "COMPLETED" ? $"UTR{_random.Next(100000000, 999999999)}" : "",
                PeriodStart = periodStart,
                PeriodEnd = periodEnd,
                CreatedAt = periodEnd.AddDays(1),
                ProcessedAt = status == "COMPLETED" ? periodEnd.AddDays(3) : null
            });
        }

        return settlements;
    }

    private List<DpcmWalletTransaction> GenerateDummyTransactions()
    {
        var transactions = new List<DpcmWalletTransaction>();
        var types = new[] { "COMMISSION", "COMMISSION", "COMMISSION", "WITHDRAWAL", "BONUS" };
        var balance = 15000m;

        for (int i = 0; i < 15; i++)
        {
            var type = types[_random.Next(types.Length)];
            var amount = type == "WITHDRAWAL" ? -_random.Next(1000, 5000) : _random.Next(100, 2000);
            balance += amount;

            transactions.Add(new DpcmWalletTransaction
            {
                TransactionId = Guid.NewGuid(),
                Type = type,
                Amount = amount,
                BalanceAfter = balance,
                Description = type switch
                {
                    "COMMISSION" => $"Commission from DP deliveries",
                    "WITHDRAWAL" => "Bank transfer withdrawal",
                    "BONUS" => "Performance bonus",
                    _ => "Transaction"
                },
                ReferenceId = $"TXN-{DateTime.Now.AddDays(-i):yyyyMMdd}-{(1000 + i):D4}",
                CreatedAt = DateTime.Now.AddDays(-i)
            });
        }

        return transactions.OrderByDescending(t => t.CreatedAt).ToList();
    }

    #endregion

    #region Notifications

    /// <summary>
    /// DPCM Notifications
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Notifications(string? filter = null, int page = 1)
    {
        var userId = GetUserId();

        var model = new DpcmNotificationsViewModel
        {
            Page = page,
            PageSize = 20,
            UnreadCount = 5,
            TotalCount = 25,
            TotalPages = 2,
            Notifications = GenerateDummyNotifications(filter == "unread")
        };

        ViewData["Title"] = "Notifications";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkNotificationRead(Guid id)
    {
        // In production, mark the notification as read
        TempData["Success"] = "Notification marked as read.";
        return RedirectToAction(nameof(Notifications));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllNotificationsRead()
    {
        // In production, mark all notifications as read
        TempData["Success"] = "All notifications marked as read.";
        return RedirectToAction(nameof(Notifications));
    }

    private List<DpcmNotificationItem> GenerateDummyNotifications(bool unreadOnly)
    {
        var notifications = new List<DpcmNotificationItem>
        {
            new() { Id = Guid.NewGuid(), Type = "SUCCESS", Title = "New DP Onboarded", Message = "Rahul Sharma has joined your network and completed registration.", IsRead = false, CreatedAt = DateTime.Now.AddHours(-2), ActionUrl = "/Dpcm/MyDPs" },
            new() { Id = Guid.NewGuid(), Type = "INFO", Title = "Commission Credited", Message = "₹1,250 commission credited to your wallet for last week's deliveries.", IsRead = false, CreatedAt = DateTime.Now.AddHours(-5), ActionUrl = "/Dpcm/Wallet" },
            new() { Id = Guid.NewGuid(), Type = "WARNING", Title = "DP KYC Pending", Message = "Amit Kumar's KYC verification is pending for 5 days.", IsRead = false, CreatedAt = DateTime.Now.AddDays(-1), ActionUrl = "/Dpcm/MyDPs?status=PENDING" },
            new() { Id = Guid.NewGuid(), Type = "ALERT", Title = "DP Performance Alert", Message = "Vijay Singh has 3 complaints this week. Please review.", IsRead = false, CreatedAt = DateTime.Now.AddDays(-1), ActionUrl = "#" },
            new() { Id = Guid.NewGuid(), Type = "SUCCESS", Title = "Settlement Processed", Message = "Your weekly settlement of ₹12,500 has been processed.", IsRead = false, CreatedAt = DateTime.Now.AddDays(-2), ActionUrl = "/Dpcm/SettlementReport" },
            new() { Id = Guid.NewGuid(), Type = "INFO", Title = "System Update", Message = "New features added to the DPCM dashboard. Check it out!", IsRead = true, CreatedAt = DateTime.Now.AddDays(-3) },
            new() { Id = Guid.NewGuid(), Type = "SUCCESS", Title = "DP Activated", Message = "Priya Patel has been activated and can now accept deliveries.", IsRead = true, CreatedAt = DateTime.Now.AddDays(-4), ActionUrl = "/Dpcm/MyDPs" },
            new() { Id = Guid.NewGuid(), Type = "INFO", Title = "Monthly Report Available", Message = "Your commission report for last month is ready.", IsRead = true, CreatedAt = DateTime.Now.AddDays(-5), ActionUrl = "/Dpcm/CommissionReport" }
        };

        return unreadOnly ? notifications.Where(n => !n.IsRead).ToList() : notifications;
    }

    #endregion

    #region Seed Data

    /// <summary>
    /// Seed dummy delivery partners for this DPCM
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SeedDeliveryPartners(int count = 10)
    {
        var userId = GetUserId();

        try
        {
            var dpcm = await _context.DPCManagers.FirstOrDefaultAsync(d => d.UserId == userId);
            if (dpcm == null)
            {
                TempData["Error"] = "DPCM profile not found. Please complete registration first.";
                return RedirectToAction(nameof(Dashboard));
            }

            var result = await _dummyDataSeeder.SeedDeliveryPartnersAsync(count, dpcm.Id);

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
            _logger.LogError(ex, "Error seeding DPs for DPCM {UserId}", userId);
            TempData["Error"] = "Failed to seed delivery partners.";
        }

        return RedirectToAction(nameof(Dashboard));
    }

    #endregion

    #region Session Management

    private const string SessionKey = "DpcmRegistration";

    private void SaveToSession(DpcmRegistrationViewModel model)
    {
        HttpContext.Session.SetString($"{SessionKey}_FullName", model.PersonalInfo.FullName ?? "");
        HttpContext.Session.SetString($"{SessionKey}_Email", model.PersonalInfo.Email ?? "");
        if (model.PersonalInfo.DOB.HasValue)
            HttpContext.Session.SetString($"{SessionKey}_DOB", model.PersonalInfo.DOB.Value.ToString("yyyy-MM-dd"));
        HttpContext.Session.SetString($"{SessionKey}_Gender", model.PersonalInfo.Gender ?? "");
        HttpContext.Session.SetString($"{SessionKey}_AddressLine1", model.PersonalInfo.AddressLine1 ?? "");
        HttpContext.Session.SetString($"{SessionKey}_AddressLine2", model.PersonalInfo.AddressLine2 ?? "");
        HttpContext.Session.SetString($"{SessionKey}_City", model.PersonalInfo.City ?? "");
        HttpContext.Session.SetString($"{SessionKey}_State", model.PersonalInfo.State ?? "");
        HttpContext.Session.SetString($"{SessionKey}_Pincode", model.PersonalInfo.Pincode ?? "");

        HttpContext.Session.SetString($"{SessionKey}_AccountHolderName", model.BankDetails.AccountHolderName ?? "");
        HttpContext.Session.SetString($"{SessionKey}_AccountNumber", model.BankDetails.AccountNumber ?? "");
        HttpContext.Session.SetString($"{SessionKey}_ConfirmAccountNumber", model.BankDetails.ConfirmAccountNumber ?? "");
        HttpContext.Session.SetString($"{SessionKey}_IFSCCode", model.BankDetails.IFSCCode ?? "");
        HttpContext.Session.SetString($"{SessionKey}_BankName", model.BankDetails.BankName ?? "");
        HttpContext.Session.SetString($"{SessionKey}_BranchName", model.BankDetails.BranchName ?? "");

        HttpContext.Session.SetString($"{SessionKey}_PAN", model.KycDocuments.PAN ?? "");
    }

    private void LoadFromSession(DpcmRegistrationViewModel model)
    {
        // Helper to get session value only if model value is empty (preserve form data over session)
        string GetSessionOrModel(string sessionKey, string? modelValue)
        {
            if (!string.IsNullOrEmpty(modelValue))
                return modelValue;
            return HttpContext.Session.GetString(sessionKey) ?? "";
        }

        model.PersonalInfo.FullName = GetSessionOrModel($"{SessionKey}_FullName", model.PersonalInfo.FullName);
        model.PersonalInfo.Email = GetSessionOrModel($"{SessionKey}_Email", model.PersonalInfo.Email);
        var dobStr = HttpContext.Session.GetString($"{SessionKey}_DOB");
        if (!model.PersonalInfo.DOB.HasValue && !string.IsNullOrEmpty(dobStr) && DateTime.TryParse(dobStr, out var dob))
            model.PersonalInfo.DOB = dob;
        model.PersonalInfo.Gender = GetSessionOrModel($"{SessionKey}_Gender", model.PersonalInfo.Gender);
        model.PersonalInfo.AddressLine1 = GetSessionOrModel($"{SessionKey}_AddressLine1", model.PersonalInfo.AddressLine1);
        model.PersonalInfo.AddressLine2 = GetSessionOrModel($"{SessionKey}_AddressLine2", model.PersonalInfo.AddressLine2);
        model.PersonalInfo.City = GetSessionOrModel($"{SessionKey}_City", model.PersonalInfo.City);
        model.PersonalInfo.State = GetSessionOrModel($"{SessionKey}_State", model.PersonalInfo.State);
        model.PersonalInfo.Pincode = GetSessionOrModel($"{SessionKey}_Pincode", model.PersonalInfo.Pincode);

        model.BankDetails.AccountHolderName = GetSessionOrModel($"{SessionKey}_AccountHolderName", model.BankDetails.AccountHolderName);
        model.BankDetails.AccountNumber = GetSessionOrModel($"{SessionKey}_AccountNumber", model.BankDetails.AccountNumber);
        model.BankDetails.ConfirmAccountNumber = GetSessionOrModel($"{SessionKey}_ConfirmAccountNumber", model.BankDetails.ConfirmAccountNumber);
        model.BankDetails.IFSCCode = GetSessionOrModel($"{SessionKey}_IFSCCode", model.BankDetails.IFSCCode);
        model.BankDetails.BankName = GetSessionOrModel($"{SessionKey}_BankName", model.BankDetails.BankName);
        model.BankDetails.BranchName = GetSessionOrModel($"{SessionKey}_BranchName", model.BankDetails.BranchName);

        model.KycDocuments.PAN = GetSessionOrModel($"{SessionKey}_PAN", model.KycDocuments.PAN);
    }

    private void ClearSession()
    {
        var keys = new[]
        {
            "FullName", "Email", "DOB", "Gender",
            "AddressLine1", "AddressLine2", "City", "State", "Pincode",
            "AccountHolderName", "AccountNumber", "ConfirmAccountNumber", "IFSCCode", "BankName", "BranchName",
            "PAN"
        };

        foreach (var key in keys)
        {
            HttpContext.Session.Remove($"{SessionKey}_{key}");
        }
    }

    #endregion
}
