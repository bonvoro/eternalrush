using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Profiling;

namespace Code.MainMenu
{
    public class PerformanceMetrics : MonoBehaviour
    {
        [Header("Settings")]
        [Tooltip("Як часто збирати метрики (в секундах)")]
        public float sampleInterval = 1f;

        [Tooltip("Записувати метрики у файл")]
        public bool logToFile = true;

        // FPS метрики
        private float fps;
        private int frameCount;
        private float deltaTime;
        private float updateTimer;

        // Memory метрики (MB)
        private float totalMemory;
        private float usedMemory;
        private float monoMemory;
        private float gfxMemory;

        // CPU/GPU метрики
        private float cpuTime;
        private float renderTime;

        // Додаткові метрики
        private float startTime;
        private float loadTime;
        private int drawCalls;
        private int triangles;

        // Зберігання даних
        private List<MetricSnapshot> snapshots = new List<MetricSnapshot>();
        private string logFilePath;

        public static PerformanceMetrics Instance;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            startTime = Time.realtimeSinceStartup;
            loadTime = startTime;

            if (logToFile)
            {
                string timestamp = System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                logFilePath = Path.Combine(Application.persistentDataPath, $"performance_log_{timestamp}.csv");

                string header =
                    "Time,FPS,TotalMemoryMB,UsedMemoryMB,MonoMemoryMB,GfxMemoryMB,CPUTimeMs,RenderTimeMs,DrawCalls,Triangles\n";

                File.WriteAllText(logFilePath, header);

                Debug.Log($"Performance log created at: {logFilePath}");
            }

            StartCoroutine(CollectMetrics());
        }

        private void Update()
        {
            frameCount++;
            deltaTime += Time.unscaledDeltaTime;
            updateTimer += Time.unscaledDeltaTime;

            if (!(updateTimer >= sampleInterval)) return;
            fps = frameCount / deltaTime;
            frameCount = 0;
            deltaTime = 0f;
            updateTimer = 0f;
        }

        private IEnumerator CollectMetrics()
        {
            while (true)
            {
                yield return new WaitForSeconds(sampleInterval);

                CollectMemoryMetrics();
                CollectRenderingMetrics();

                MetricSnapshot snapshot = new MetricSnapshot
                {
                    time = Time.realtimeSinceStartup - startTime,
                    fps = fps,
                    totalMemoryMB = totalMemory,
                    usedMemoryMB = usedMemory,
                    monoMemoryMB = monoMemory,
                    gfxMemoryMB = gfxMemory,
                    cpuTimeMs = cpuTime,
                    renderTimeMs = renderTime,
                    drawCalls = drawCalls,
                    triangles = triangles
                };

                snapshots.Add(snapshot);

                if (logToFile)
                    LogToFile(snapshot);
            }
        }

        private void CollectMemoryMetrics()
        {
            totalMemory = Profiler.GetTotalReservedMemoryLong() / (1024f * 1024f);
            usedMemory = Profiler.GetTotalAllocatedMemoryLong() / (1024f * 1024f);
            monoMemory = Profiler.GetMonoHeapSizeLong() / (1024f * 1024f);
            gfxMemory = Profiler.GetAllocatedMemoryForGraphicsDriver() / (1024f * 1024f);
        }

        private void CollectRenderingMetrics()
        {
            cpuTime = Time.deltaTime * 1000f;
            renderTime = Time.smoothDeltaTime * 1000f;

#if UNITY_EDITOR
            drawCalls = UnityEditor.UnityStats.batches;
            triangles = UnityEditor.UnityStats.triangles;
#else
            drawCalls = 0;
            triangles = 0;
#endif
        }

        private void LogToFile(MetricSnapshot snapshot)
        {
            string line =
                $"{snapshot.time:F2},{snapshot.fps:F1},{snapshot.totalMemoryMB:F2}," +
                $"{snapshot.usedMemoryMB:F2},{snapshot.monoMemoryMB:F2},{snapshot.gfxMemoryMB:F2}," +
                $"{snapshot.cpuTimeMs:F2},{snapshot.renderTimeMs:F2},{snapshot.drawCalls},{snapshot.triangles}\n";

            File.AppendAllText(logFilePath, line);
        }

        private void OnApplicationQuit()
        {
            SaveSummary();
        }

        private void SaveSummary()
        {
            if (snapshots.Count == 0) return;

            float avgFps = 0, minFps = float.MaxValue, maxFps = 0;
            float avgMemory = 0, maxMemory = 0;

            foreach (var s in snapshots)
            {
                avgFps += s.fps;
                minFps = Mathf.Min(minFps, s.fps);
                maxFps = Mathf.Max(maxFps, s.fps);

                avgMemory += s.usedMemoryMB;
                maxMemory = Mathf.Max(maxMemory, s.usedMemoryMB);
            }

            avgFps /= snapshots.Count;
            avgMemory /= snapshots.Count;

            string summary =
                $"\n=== PERFORMANCE SUMMARY ===\n" +
                $"Session Duration: {snapshots[snapshots.Count - 1].time:F1}s\n" +
                $"FPS: Avg={avgFps:F1}, Min={minFps:F1}, Max={maxFps:F1}\n" +
                $"Memory: Avg={avgMemory:F1}MB, Peak={maxMemory:F1}MB\n" +
                $"Load Time: {loadTime:F2}s\n" +
                $"Total Samples: {snapshots.Count}\n";

            Debug.Log(summary);

            if (!logToFile) return;
            File.AppendAllText(logFilePath, summary);
            Debug.Log($"Summary saved to: {logFilePath}");
        }

        public MetricSnapshot GetCurrentMetrics()
        {
            return new MetricSnapshot
            {
                time = Time.realtimeSinceStartup - startTime,
                fps = fps,
                totalMemoryMB = totalMemory,
                usedMemoryMB = usedMemory,
                monoMemoryMB = monoMemory,
                gfxMemoryMB = gfxMemory,
                cpuTimeMs = cpuTime,
                renderTimeMs = renderTime,
                drawCalls = drawCalls,
                triangles = triangles
            };
        }

        [System.Serializable]
        public struct MetricSnapshot
        {
            public float time;
            public float fps;
            public float totalMemoryMB;
            public float usedMemoryMB;
            public float monoMemoryMB;
            public float gfxMemoryMB;
            public float cpuTimeMs;
            public float renderTimeMs;
            public int drawCalls;
            public int triangles;
        }
    }
}
