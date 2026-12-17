using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

/* 
 * 原神Sophon清单文件
 * v0.1 - 2026.12.17
 *
 *
 * ! ! 这还没完成。 ! !
 */

namespace Chocola.MiHaYouSophon
{
    public class SophonChunk
    {
        public string AssetName { get; set; }
        public string AssetHash { get; set; }
        public long AssetSize { get; set; }
        public long AssetSizeDecompressed { get; set; }
        //public long CacheSize { get; set; }
        //public long CacheSizeDecompressed { get; set; }

        //public timeSpan DownloadTimeSpan { get; set; } = TimeSpan.Zero;

        //public string DownloadSpeed { get; set; } = "0 B/s";
        //public string DownloadTime { get; set; } = "0s";
        //public string DownloadProgress { get; set; } = "0%";

        //internal BundleVersions DownloadSpeedLimiter { get; set; }

        public bool Downloaded()
        {
            if (AssetSize == 0)
            {
                return true;
            }
            else
            {
                return File.Exists(AssetName) && new FileInfo(AssetName).Length == AssetSize;
            }
        }

        /*
        public long EndOffset()
        {
            return ChunkOnFileOffset + ChunkSize;
        }
        */
    }
}