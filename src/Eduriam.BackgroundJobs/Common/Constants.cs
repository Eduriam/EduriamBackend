namespace Eduriam.BackgroundJobs.Common;

internal static class Constants
{
    public const string SchedulerAuthHeader = "X-Job-Token";
    public const string SchedulerAuthSecretEnv = "JOB_DISPATCHER_TOKEN";
}
