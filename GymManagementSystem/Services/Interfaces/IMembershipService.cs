using GymManagementSystem.ViewModels.Memberships;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownMenuAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownMenuAsync(CancellationToken ct = default);
        Task<bool> CreateMembershipAsync(CreateMembershipViewModel createMembership,CancellationToken ct = default);
        Task<bool> CancelMembershipAsync(int id,CancellationToken ct = default);
    }
}
