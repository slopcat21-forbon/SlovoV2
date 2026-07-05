using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace SlovoV2.Services
{
    /// <summary>
    /// Stores information about a window's position and size for persistence.
    /// </summary>
    public class WindowStateInfo
    {
        public double? Left { get; set; }
        public double? Top { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public bool IsMaximized { get; set; }
    }

    /// <summary>
    /// Service for saving and restoring window positions and sizes across application sessions.
    /// Stores state in a JSON file at %APPDATA%/SlovoV2/window_state.json.
    /// </summary>
    public static class WindowStateService
    {
        private static readonly string ConfigPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SlovoV2",
            "window_state.json");

        private static Dictionary<string, WindowStateInfo>? _cache;

        /// <summary>
        /// Saves the current position and size of the specified window.
        /// Call this in the window's OnClosing or Closing event.
        /// </summary>
        public static void Save(Window window)
        {
            var state = new WindowStateInfo
            {
                Left = window.WindowState == WindowState.Maximized ? window.RestoreBounds.Left : window.Left,
                Top = window.WindowState == WindowState.Maximized ? window.RestoreBounds.Top : window.Top,
                Width = window.WindowState == WindowState.Maximized ? window.RestoreBounds.Width : window.Width,
                Height = window.WindowState == WindowState.Maximized ? window.RestoreBounds.Height : window.Height,
                IsMaximized = window.WindowState == WindowState.Maximized
            };

            var allStates = LoadAll();
            allStates[window.GetType().FullName!] = state;
            SaveAll(allStates);
        }

        /// <summary>
        /// Restores the position and size of the specified window.
        /// Call this in the window's constructor after InitializeComponent(),
        /// or in the Loaded event for the main window.
        /// </summary>
        public static void Restore(Window window)
        {
            var allStates = LoadAll();
            var key = window.GetType().FullName!;

            if (!allStates.TryGetValue(key, out var state))
                return;

            // Only restore if the window has explicit Width/Height in XAML (not Auto)
            // and the saved state has valid values
            if (state.Width > 0 && state.Height > 0)
            {
                window.Width = state.Width;
                window.Height = state.Height;
            }

            // Restore position only if it was saved and the window is not set to CenterOwner/CenterScreen
            if (state.Left.HasValue && state.Top.HasValue)
            {
                // Validate that the window would be visible on some screen
                var virtualWidth = SystemParameters.VirtualScreenWidth;
                var virtualHeight = SystemParameters.VirtualScreenHeight;

                // Allow the window to be partially visible (at least 100px must be on screen)
                bool isVisible =
                    state.Left.Value < virtualWidth - 100 &&
                    state.Top.Value < virtualHeight - 100 &&
                    state.Left.Value + state.Width > -100 &&
                    state.Top.Value + state.Height > -100;

                if (isVisible)
                {
                    window.WindowStartupLocation = WindowStartupLocation.Manual;
                    window.Left = state.Left.Value;
                    window.Top = state.Top.Value;
                }
            }

            // Restore maximized state (must be done after setting size and position)
            if (state.IsMaximized)
            {
                window.WindowState = WindowState.Maximized;
            }
        }

        private static Dictionary<string, WindowStateInfo> LoadAll()
        {
            if (_cache != null)
                return _cache;

            try
            {
                if (File.Exists(ConfigPath))
                {
                    var json = File.ReadAllText(ConfigPath);
                    var deserialized = JsonSerializer.Deserialize<Dictionary<string, WindowStateInfo>>(json);
                    if (deserialized != null)
                    {
                        _cache = deserialized;
                        return _cache;
                    }
                }
            }
            catch
            {
                // If file is corrupted or unreadable, return empty dictionary
            }

            _cache = new Dictionary<string, WindowStateInfo>();
            return _cache;
        }

        private static void SaveAll(Dictionary<string, WindowStateInfo> states)
        {
            _cache = states;

            try
            {
                var dir = Path.GetDirectoryName(ConfigPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                var json = JsonSerializer.Serialize(states, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ConfigPath, json);
            }
            catch
            {
                // Silently fail if we can't save
            }
        }
    }
}