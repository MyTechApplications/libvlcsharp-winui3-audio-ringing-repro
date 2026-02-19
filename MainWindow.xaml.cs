using LibVLCSharp.Shared;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Sample_LibVLCSharp_App
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Core.Initialize();

            // Create LibVLC instance with verbose logging
            _libVLC = new LibVLC("--verbose=2");

            // Create MediaPlayer
            _mediaPlayer = new MediaPlayer(_libVLC);
            videoView.Initialized += VideoView_Initialized;
            _mediaPlayer.Volume = 100;
        }
        private LibVLC? _libVLC;
        private LibVLCSharp.Shared.MediaPlayer? _mediaPlayer;
        private void VideoView_Initialized(object? sender, LibVLCSharp.Platforms.Windows.InitializedEventArgs e)
        {
            _libVLC = new LibVLC(enableDebugLogs: true, e.SwapChainOptions);
            _mediaPlayer = new LibVLCSharp.Shared.MediaPlayer(_libVLC);
        }

      
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var mediaPath = System.IO.Path.Combine(
               AppContext.BaseDirectory,
               "test_44100_stereo.mp3");

            var media = new Media(_libVLC, mediaPath, FromType.FromPath);

            // Audio options (same as your issue)
            media.AddOption(":avcodec-hw=none");
            media.AddOption(":audio-resampler=soxr");
            media.AddOption(":no-audio-time-stretch");
            media.AddOption(":stereo-mode=1");
            media.AddOption(":file-caching=3000");
            media.AddOption(":audio-channels=1");

            _mediaPlayer.Play(media);
        }
    }
}
