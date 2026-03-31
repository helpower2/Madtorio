using Madtorio.Data.Models;

namespace Madtorio.Services;

public interface IModRequestService
{
    // Queries
    Task<List<ModRequest>> GetAllRequestsAsync(ModRequestStatus? statusFilter = null);
    Task<ModRequest?> GetRequestByIdAsync(int id);
    Task<ModRequest?> GetRequestByModNameAsync(string modName);

    // Request management with IP-based round limit
    Task<int> GetIpRequestCountThisRoundAsync(string ipAddress);
    Task<bool> CanIpRequestThisRoundAsync(string ipAddress);
    Task<(ModRequest Request, bool IsNew)> CreateOrIncrementRequestAsync(string modUrl, string ipAddress);
    Task<bool> UpdateStatusAsync(int id, ModRequestStatus status);
    Task<bool> DeleteRequestAsync(int id);

    // Voting (IP-based)
    Task<bool> ToggleVoteAsync(int modRequestId, string ipAddress);
    Task<bool> HasUserVotedAsync(int modRequestId, string ipAddress);
    Task<int> GetVoteCountAsync(int modRequestId);

    // Vote reset (admin)
    Task<DateTime?> GetLastVoteResetDateAsync();
    Task<bool> ResetAllVotesAsync();

    // API
    Task<ModMetadata?> FetchModMetadataAsync(string modName);
}

public class ModMetadata
{
    public string Name { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Owner { get; set; }
    public string? Summary { get; set; }
    public string? Thumbnail { get; set; }
    public int DownloadsCount { get; set; }
    public string? Category { get; set; }
}
