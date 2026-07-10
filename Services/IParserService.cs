using System.Threading;
using System.Threading.Tasks;

namespace OddsParser.Services
{
    public interface IParserService
    {
        Task ParseJsonAsync(string jsonContent, CancellationToken cancellationToken = default);
    }
}