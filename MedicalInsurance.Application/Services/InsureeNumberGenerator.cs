using MedicalInsurance.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace MedicalInsurance.Application.Services
{
    public class InsureeNumberGenerator : IInsureeNumberGenerator
    {
        private static int _sequence = 0;
        private static bool _initialized = false;
        private static readonly object _lock = new object();
        private readonly IServiceScopeFactory _scopeFactory;

        public InsureeNumberGenerator(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public async Task<string> GenerateAsync(
            CancellationToken cancellationToken)
        {
            if (!_initialized)
            {
                lock (_lock)
                {
                    if (!_initialized)
                    {
                        if (_scopeFactory != null)
                        {
                            using var scope = _scopeFactory.CreateScope();
                            var repo = scope.ServiceProvider.GetRequiredService<IInsureeRepository>();
                            var latest = repo.GetLatestInsureeNumberAsync().GetAwaiter().GetResult();
                            
                            if (!string.IsNullOrEmpty(latest) && latest.StartsWith($"INS-{DateTime.UtcNow.Year}-"))
                            {
                                var numPart = latest.Substring(latest.LastIndexOf('-') + 1);
                                if (int.TryParse(numPart, out int lastSeq))
                                {
                                    _sequence = lastSeq;
                                }
                            }
                        }
                        _initialized = true;
                    }
                }
            }

            int currentSeq = Interlocked.Increment(ref _sequence);
            string insureeNumber =
                $"INS-{DateTime.UtcNow.Year}-{currentSeq:D6}";

            return insureeNumber;
        }
    }
}