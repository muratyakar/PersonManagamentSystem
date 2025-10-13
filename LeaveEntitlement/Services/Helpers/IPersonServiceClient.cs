namespace LeaveEntitlementService.Services.Helpers
{
    public interface IPersonServiceClient
    {
        Task<bool> PersonExistsAsync(int personId);
    }
}
