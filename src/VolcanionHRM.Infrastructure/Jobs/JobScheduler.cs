using Hangfire;
using Microsoft.Extensions.DependencyInjection;

namespace VolcanionHRM.Infrastructure.Jobs;

public static class JobScheduler
{
    public static void ConfigureRecurringJobs()
    {
        // Check expired documents daily at 2 AM
        RecurringJob.AddOrUpdate<DocumentExpiryJob>(
            "check-expired-documents",
            job => job.CheckExpiredDocuments(),
            "0 2 * * *", // Daily at 2:00 AM
            new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.Local
            });

        // Check expiring contracts daily at 3 AM
        RecurringJob.AddOrUpdate<ContractExpiryJob>(
            "check-expiring-contracts",
            job => job.CheckExpiringContracts(),
            "0 3 * * *", // Daily at 3:00 AM
            new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.Local
            });

        // Update KPI statuses daily at 4 AM
        RecurringJob.AddOrUpdate<KPIProgressJob>(
            "update-kpi-statuses",
            job => job.UpdateKPIStatuses(),
            "0 4 * * *", // Daily at 4:00 AM
            new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.Local
            });

        // Sync attendance from devices every 15 minutes
        RecurringJob.AddOrUpdate<AttendanceSyncJob>(
            "sync-attendance-devices",
            job => job.SyncAttendanceFromDevices(),
            "*/15 * * * *", // Every 15 minutes
            new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.Local
            });
    }
}
