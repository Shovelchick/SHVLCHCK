using System.Security.Cryptography;

namespace Shvlchck.Cli.Setup;

/// <summary>Downloads files, and accepts only the exact ones the engine expects.</summary>
internal sealed class VerifiedDownloader(HttpClient httpClient)
{
    /// <summary>Returns the file's contents.</summary>
    /// <param name="url">Where to download the file.</param>
    /// <param name="expectedSha256">The expected checksum, as lowercase hexadecimal.</param>
    public async Task<byte[]> DownloadAsync(Uri url, string expectedSha256)
    {
        byte[] contents = await DownloadAsync(url);
        CheckChecksum(contents, url, expectedSha256);
        return contents;
    }

    private async Task<byte[]> DownloadAsync(Uri url)
    {
        try
        {
            return await httpClient.GetByteArrayAsync(url);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            throw new SetupException(
                $"Could not download {url}. Check the internet connection and try again. {exception.Message}", exception);
        }
    }

    private static void CheckChecksum(byte[] contents, Uri url, string expectedSha256)
    {
        string actualSha256 = Convert.ToHexStringLower(SHA256.HashData(contents));

        if (actualSha256 != expectedSha256)
        {
            throw new SetupException(
                $"The file from {url} is not the one the engine expects, so it was not installed. "
                    + $"Expected SHA-256 {expectedSha256}, but got {actualSha256}. "
                    + "The download may be damaged, so try again. If it keeps happening, do not use the file.");
        }
    }
}
