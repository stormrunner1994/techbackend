using System.Collections.Concurrent;

namespace Task1Backend.Services
{
    public sealed class VerificationRecord
    {
        public required string Code { get; init; }
        public required DateTimeOffset ExpiresAt { get; init; }
    }

    public interface IVerificationCodeStore
    {
        void Set(string emailNormalized, string code, DateTimeOffset expiresAt);
        bool TryGet(string emailNormalized, out VerificationRecord record);
        void Remove(string emailNormalized);
    }

    public sealed class InMemoryVerificationCodeStore : IVerificationCodeStore
    {
        private readonly ConcurrentDictionary<string, VerificationRecord> _codes = new();

        public void Set(string emailNormalized, string code, DateTimeOffset expiresAt)
            => _codes[emailNormalized] = new VerificationRecord { Code = code, ExpiresAt = expiresAt };

        public bool TryGet(string emailNormalized, out VerificationRecord record)
            => _codes.TryGetValue(emailNormalized, out record!);

        public void Remove(string emailNormalized)
            => _codes.TryRemove(emailNormalized, out _);
    }
}