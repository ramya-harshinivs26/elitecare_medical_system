using MedicalInsurance.Application.Interfaces;

namespace MedicalInsurance.Application.Services
{
    public class PolicyNumberGenerator
        : IPolicyNumberGenerator
    {
        private readonly IPolicyRepository _policyRepository;

        public PolicyNumberGenerator(IPolicyRepository policyRepository)
        {
            _policyRepository = policyRepository;
        }

        public async Task<string> GenerateAsync(
            string policyPlanId,
            CancellationToken cancellationToken)
        {
            // Step 1: Find the actual maximum sequence number across ALL policies in the DB.
            // This is the root-cause fix — the old code used "latest by CreatedDate" which
            // could return a record whose sequence was NOT the highest, causing duplicates.
            int maxSequence = await _policyRepository.GetMaxPolicySequenceAsync(cancellationToken);
            int nextSequence = maxSequence + 1;

            // Step 2: Collision-check loop — keep incrementing until we find a number
            // that does not already exist (safety net for race conditions).
            string candidate;
            do
            {
                candidate = $"POL-{policyPlanId}-{DateTime.UtcNow.Year}-{nextSequence:D6}";
                bool exists = await _policyRepository.PolicyNumberExistsAsync(candidate, cancellationToken);
                if (!exists) break;
                nextSequence++;
            }
            while (true);

            return candidate;
        }
    }
}