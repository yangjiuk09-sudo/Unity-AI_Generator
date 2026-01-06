using System.Threading.Tasks;

namespace AIUIGenerator.Editor.Services
{
    public interface IAIProvider
    {
        Task<string> GenerateContentAsync(string prompt);
    }
}
