using AutoMapper;
using Gym_Project.Entities;
using Gym_Project.Reposotries.Interfaces;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModel.Member;

namespace Gym_Project.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;
        private readonly IMapper mapper;
        private readonly IMembershipRepository membershipRepo;

        public MemberService(
                IMemberRepository memberRepo,
                IMapper mapper,
                IMembershipRepository membershipRepo)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
            this.membershipRepo = membershipRepo;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);
            return mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if (member is null) return null;

            var viewModel = mapper.Map<MemberDetailsViewModel>(member);

            var activeMembership = member.Memberships?
                .OrderByDescending(ms => ms.EndDate)
                .FirstOrDefault();

            if (activeMembership is not null)
            {
                viewModel.PlanName = activeMembership.Plan?.Name;
                viewModel.MemberShipStatus = activeMembership.Status;
                viewModel.MemberShipStartDate = activeMembership.StartDate.ToShortDateString();
                viewModel.MemberShipEndDate = activeMembership.EndDate.ToShortDateString();
            }

            return viewModel;
        }

        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            bool emailOrPhoneExists = await memberRepo.CheckEmailPhoneAsync(
                m => m.Email == createMember.Email || m.PhoneNumber == createMember.Phone, ct);

            if (emailOrPhoneExists) return false;

            var member = mapper.Map<Member>(createMember);
            return await memberRepo.AddAsync(member, ct) > 0;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if (member is null) return null;

            return mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(m => m.ID == id, ct);
            if (member is null) return false;

            bool emailOrPhoneExists = await memberRepo.CheckEmailPhoneAsync(
                m => m.ID != id && (m.Email == updateMember.Email || m.PhoneNumber == updateMember.Phone), ct);

            if (emailOrPhoneExists) return false;

            mapper.Map(updateMember, member);
            member.UpdatedAt = DateTime.Now;

            return await memberRepo.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.ID == id, ct: ct); // use M.Id if your PK property is Id
            if (member is null) return false;

            // Delete
            // Business Rule : You Cannot Delete Member Has Active Membership

            var flag = await membershipRepo.AnyAsync(M => M.MemberId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;

            return await memberRepo.DeleteAsync(member, ct) > 0;
        }
    }
}