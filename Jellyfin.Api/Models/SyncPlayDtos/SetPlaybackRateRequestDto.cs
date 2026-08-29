namespace Jellyfin.Api.Models.SyncPlayDtos;

/// <summary>
/// A request to change a SyncPlay group's shared playback rate.
/// </summary>
public class SetPlaybackRateRequestDto
{
    /// <summary>
    /// Gets or sets the playback rate.
    /// </summary>
    /// <value>The playback rate.</value>
    public float PlaybackRate { get; set; }
}
