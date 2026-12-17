using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

/* 
 * 原神Sophon下载器
 * v0.1 - 2026.12.17
 *
 *
 * ! ! 这还没完成。 ! !
 */

namespace Chocola.MiHaYouSophon
{

    public class SophonDownloader
    {
        private bool _disposed;
        private Stream httpResponseStream;
        private Stream sourceStream;
        private Stream outStream;

        public void SophonPause()
        {
            ThrowDisposed();
            //_chunkDownloader?.SophonPause();
        }

    public void SophonCancel()
    {
        if (_disposed) return;
        //_chunkDownloader?.SophonCancel();
    }

        private async Task DisposeStreamsAsync()
        {
            await using var output = outStream;
            await using var source = sourceStream;
            await using var response = httpResponseStream;

            httpResponseStream = null;
            sourceStream = null;
            outStream = null;

        }

         private void ThrowDisposed()
         {
            if (_disposed)
            throw new ObjectDisposedException(nameof(SophonDownloader));
         }
    }
}
