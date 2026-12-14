using Cadeira.Domain;

namespace Cadeira.Business.Interfaces.Services;

public interface IMemberPassword
{
    string Hash(Member member, string password);
    bool Verify(Member member, string password);
}
