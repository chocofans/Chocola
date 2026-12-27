using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.IO;
using System.Windows.Input;
using System.Windows.Media;

/*  [音乐播放器] by Chocofan
*   [更新历史]
*       Version 0.14.60 : 2026/12/25 : 暂停与播放
*       Version 0.14.22 : 2026/12/22 : XAML 绑定
*       Version 0.12.02 : 2026/12/17 : 生产开始
*/

namespace Chocola.Utils
{
    internal sealed class MusicPlayer : ObservableObject, IDisposable
    {
        // 稍后可以在这里添加赛道照片 (string MediaArt)
        private static readonly (string File, string Title, string Artist)[] Tracks = 
        {
            ("致美好.flac", "To The Beautiful（《卡拉彼丘》概念主题曲）", "KOCHO / 卡拉彼丘"),
            ("夏尔.mp3", "シャルル Arranged by ちょこふぁん【歌ってみた】", "chocofan"),
            ("失落之蓝 ～花～.mp3", "LostBlue ~flower~", "fractrick")
        };


        /*
        // 最终可以将其迁移到 Web 功能
        private static readonly (string File, string Title, string Artist, string URL)[] TracksWeb = 
        {
            ("Beautiful World", "Kanami", "https://chocola-api.columbina.pl/assets/res/Beautiful_World.flac"),
        };
        */

        private readonly MediaPlayer player = new();
        private int index;
        private string path;
        private bool playing;

        public ICommand Toggle { get; }
        public string Title => Tracks[index].Title;
        public string Artist => Tracks[index].Artist;
        public bool Playing
        {
            get => playing;
            private set => SetProperty(ref playing, value);
        }


        public MusicPlayer()
        {
            Toggle = new RelayCommand(PlayPause);
            player.MediaEnded += (_, _) => Advance();
            player.MediaFailed += (_, _) => Failed();
        }

        public void PlayPause()
        {
            if (Playing)
            {
                player.Pause();
                Playing = false;
                return;
            }


            try
            {
                if (path == null)
                {
                    var file = Tracks[index].File;
                    var temp = Path.Combine(Path.GetTempPath(), $"Chocola_{Guid.NewGuid():N}{Path.GetExtension(file)}");
                    using (var stream = typeof(MusicPlayer).Assembly.GetManifestResourceStream("Chocola.Music." + file)
                        ?? throw new FileNotFoundException(file))
                    using (var output = new FileStream(temp, FileMode.CreateNew, FileAccess.Write))
                    {
                        path = temp;
                        stream.CopyTo(output);
                    }
                    player.Open(new Uri(path));
                }
                Playing = true;
                player.Play();
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException)
            {
                Failed();
            }
        }

        private void Failed()
        {
            var title = Title;
            Advance();
            System.Windows.MessageBox.Show(TextMap.Get("MusicError"), title);
        }

        /// <summary>
        /// 下一首 (A)
        /// </summary>
        private void Advance()
        {
            Release();
            index = (index + 1) % Tracks.Length;
            OnPropertyChanged(nameof(Title));
            OnPropertyChanged(nameof(Artist)); // Albumn Photo
        }

        private void Release()
        {
            Playing = false;
            player.Close();
            if (path == null) return;
            try { File.Delete(path); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            path = null;
        }

        public void Dispose() => Release();
    }
}
