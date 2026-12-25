using System.Buffers.Text;
using System.Text.Json.Serialization;
using FastEndpoints;
using FluentValidation;

namespace Viewarr.Modules.Downloads.Contracts.Requests;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type", InferClosedTypePolymorphism = true)]
public closed record DownloadRequest(string? OutputDirectory)
{
    public sealed class Validator : Validator<DownloadRequest>
    {
        public Validator()
        {
            RuleFor(x => x)
                .SetInheritanceValidator(x =>
                {
                    x.Add(new DirectDownload.Validator());
                    x.Add(new TorrentDownload.Validator());
                });
        }
    }
}

public sealed record DirectDownload(string Link, string? OutputDirectory) : DownloadRequest(OutputDirectory)
{
    public new sealed class Validator : Validator<DirectDownload>
    {
        public Validator()
        {
            RuleFor(x => x.Link)
                .NotEmpty()
                .Must(BeHttpOrMagnet)
                .WithMessage("Link must be an absolute http(s) URL or a magnet link.");
        }

        private static bool BeHttpOrMagnet(string? link)
        {
            if (string.IsNullOrWhiteSpace(link))
                return false;

            if (link.StartsWith("magnet:?", StringComparison.OrdinalIgnoreCase))
                return IsValidMagnet(link);

            return Uri.TryCreate(link, UriKind.Absolute, out var uri)
                   && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
                   && !string.IsNullOrEmpty(uri.Host);
        }

        private static bool IsValidMagnet(string link)
        {
            var query = link.AsSpan("magnet:?".Length);

            foreach (var part in query.ToString().Split('&', StringSplitOptions.RemoveEmptyEntries))
                if (part.StartsWith("xt=urn:", StringComparison.OrdinalIgnoreCase)
                    || part.StartsWith("xt.", StringComparison.OrdinalIgnoreCase))
                    return true;

            return false;
        }
    }
}

public sealed record TorrentDownload(string Torrent, string? OutputDirectory) : DownloadRequest(OutputDirectory)
{
    public new sealed class Validator : Validator<TorrentDownload>
    {
        public Validator()
        {
            RuleFor(x => x.Torrent)
                .NotEmpty()
                .Must(x => Base64Url.IsValid(x))
                .WithMessage("Must be Base64Url encoded");
        }
    }
}