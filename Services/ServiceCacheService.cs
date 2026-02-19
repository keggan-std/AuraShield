#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace AuraShield.Services
{
    public class ServiceCacheService
    {
        private static readonly string CacheFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AuraShield",
            "service_cache.json");

        private static readonly TimeSpan CacheMaxAge = TimeSpan.FromHours(24);

        /// <summary>
        /// Returns true if a non-expired cache file exists.
        /// </summary>
        public bool CacheExists()
        {
            if (!File.Exists(CacheFilePath)) return false;

            try
            {
                var lastWrite = File.GetLastWriteTimeUtc(CacheFilePath);
                return (DateTime.UtcNow - lastWrite) < CacheMaxAge;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<ServiceCacheEntry>> LoadCacheAsync()
        {
            try
            {
                if (!File.Exists(CacheFilePath))
                    return new List<ServiceCacheEntry>();

                string json = await File.ReadAllTextAsync(CacheFilePath);
                var cache = JsonSerializer.Deserialize<ServiceCacheData>(json);
                return cache?.Services ?? new List<ServiceCacheEntry>();
            }
            catch
            {
                return new List<ServiceCacheEntry>();
            }
        }

        public async Task SaveCacheAsync(List<ServiceCacheEntry> services)
        {
            try
            {
                string? directory = Path.GetDirectoryName(CacheFilePath);
                if (directory != null && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var cache = new ServiceCacheData
                {
                    Version = 1,
                    CachedAt = DateTime.UtcNow,
                    Services = services
                };

                string json = JsonSerializer.Serialize(cache, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(CacheFilePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving service cache: {ex.Message}");
            }
        }
    }

    public class ServiceCacheData
    {
        public int Version { get; set; }
        public DateTime CachedAt { get; set; }
        public List<ServiceCacheEntry> Services { get; set; } = new();
    }

    public class ServiceCacheEntry
    {
        public string ServiceName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string ExecutablePath { get; set; } = string.Empty;
        public string StartMode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Importance { get; set; } = string.Empty;
    }
}
