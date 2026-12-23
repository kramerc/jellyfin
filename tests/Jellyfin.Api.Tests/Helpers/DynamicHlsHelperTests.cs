using Jellyfin.Api.Helpers;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.MediaEncoding;
using MediaBrowser.Controller.Streaming;
using MediaBrowser.Model.Dto;
using MediaBrowser.Model.Entities;
using Moq;
using Xunit;

namespace Jellyfin.Api.Tests.Helpers;

public class DynamicHlsHelperTests
{
    [Theory]
    [InlineData("mpeg2video", null, true)]
    [InlineData("h264", null, true)]
    [InlineData("hevc", null, false)]
    [InlineData("mpeg2video", 600000000L, false)]
    public void ShouldAdvertiseClosedCaptions_OnlyForCapableLiveVideo(string codec, long? runTimeTicks, bool expected)
    {
        using var state = CreateState(new VideoRequestDto());
        state.RunTimeTicks = runTimeTicks;
        state.VideoStream = new MediaStream { Type = MediaStreamType.Video, Codec = codec };

        Assert.Equal(expected, DynamicHlsHelper.ShouldAdvertiseClosedCaptions(state));
    }

    [Fact]
    public void ShouldAdvertiseClosedCaptions_AudioRequest_ReturnsFalse()
    {
        using var state = CreateState(new StreamingRequestDto());

        Assert.False(DynamicHlsHelper.ShouldAdvertiseClosedCaptions(state));
    }

    [Fact]
    public void GetClosedCaptionsMediaTag_DeclaresPrimaryChannelWithoutUri()
    {
        var tag = DynamicHlsHelper.GetClosedCaptionsMediaTag();

        Assert.StartsWith("#EXT-X-MEDIA:TYPE=CLOSED-CAPTIONS,GROUP-ID=\"cc\"", tag, System.StringComparison.Ordinal);
        Assert.Contains("INSTREAM-ID=\"CC1\"", tag, System.StringComparison.Ordinal);
        Assert.DoesNotContain("URI=", tag, System.StringComparison.Ordinal);
    }

    private static StreamState CreateState(StreamingRequestDto request)
        => new(Mock.Of<IMediaSourceManager>(), TranscodingJobType.Hls, Mock.Of<ITranscodeManager>())
        {
            Request = request,
            MediaSource = new MediaSourceInfo()
        };
}
