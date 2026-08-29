#nullable disable

using System.Threading;
using MediaBrowser.Controller.Session;
using MediaBrowser.Model.SyncPlay;

namespace MediaBrowser.Controller.SyncPlay.PlaybackRequests
{
    /// <summary>
    /// A request to change the SyncPlay group's shared playback rate.
    /// </summary>
    public class SetPlaybackRateRequest : AbstractPlaybackRequest
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SetPlaybackRateRequest"/> class.
        /// </summary>
        /// <param name="playbackRate">The requested playback rate.</param>
        public SetPlaybackRateRequest(float playbackRate)
        {
            PlaybackRate = playbackRate;
        }

        /// <summary>
        /// Gets the requested playback rate.
        /// </summary>
        /// <value>The requested playback rate.</value>
        public float PlaybackRate { get; }

        /// <inheritdoc />
        public override PlaybackRequestType Action { get; } = PlaybackRequestType.SetPlaybackRate;

        /// <inheritdoc />
        public override void Apply(IGroupStateContext context, IGroupState state, SessionInfo session, CancellationToken cancellationToken)
        {
            state.HandleRequest(this, context, state.Type, session, cancellationToken);
        }
    }
}
