using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Code
{
    public class PlatformGenerator : MonoBehaviour
    {
        [Header("Platform Settings")]
        public GameObject[] platformPrefabs;
        public int platformsAhead = 5;
        public float platformLength = 10f;
        public Transform player;
        public float recycleDistance = 20f;
        private float _platformHeight = 4.25f;
        public float heightOffset = 1.005f;

        [Header("Coins Settings")]
        public GameObject coinPrefab;
        public int maxCoinsPerPlatform = 5;
        public float coinHeight = 1f;
        public float coinSpacing = 1f;
        public float coinMinDistanceFromEdge = 0.5f;
        public float coinMinDistanceFromObstacle = 1.5f;

        [Header("Obstacles Settings")]
        public GameObject obstacleSingleJumpPrefab;
        public float obstacleChance = 0.5f;
        public float obstacleHeightOffset = 0.5f;
        public float obstacleMinDistanceFromEdge = 1f;
        public float obstacleMinDistanceFromCoin = 1.5f;
        public float obstacleMinDistanceFromObstacle = 2.0f;
        public float obstacleMinSpawnDistance = 5f;
        public int obstaclePlacementAttempts = 15;

        [Header("Slide-obstacle Settings")]
        public GameObject obstacleSlidePrefab;
        public float slideObstacleChance = 0.1f;
        public float slideObstacleHeightOffset = 0.6f;
        public float slideObstacleMinDistanceFromEdge = 1f;
        public float slideObstacleMinDistanceFromCoin = 1.5f;
        public float slideObstacleMinDistanceFromObstacle = 2.0f;
        public int slideObstaclePlacementAttempts = 12;

        [Tooltip("Мінімальний додатковий простір перед slide (щоб single не став надто близько перед slide).")]
        public float slideRequiredClearanceBefore = 1.2f;

        [Header("Obstacle Spacing")]
        [Tooltip("Мінімальна відстань між single-jump та slide перешкодами")]
        public float minDistanceBetweenSingleAndSlide = 3f;

        [Tooltip("Наскільки швидко зростає шанс появи slide-перешкоди (в шанс/хвилину).")]
        public float slideObstacleChanceIncreasePerMinute = 0.02f;

        [Header("Obstacle Spawn Progression")]
        [Tooltip("Максимальний шанс для будь-якого виду перешкоди (0..1).")]
        public float obstacleChanceMax = 0.33f;

        [Tooltip("Набір приростів шансів в одиницях шанс/хвилина. Налаштовуй у Inspector.")]
        public float obstacleChanceIncreasePerMinute = 0.04f;
        public float doubleObstacleChanceIncreasePerMinute = 0.02f;

        // Double-jump (long) obstacle settings
        public GameObject obstacleDoubleJumpPrefab;
        public float longObstacleLength = 6f;
        public float doubleObstacleHeightOffset = 1.0f;
        public float doubleObstacleChance = 0.15f;
        public float longObstacleCoinHeight = 0.5f;
        public float longObstacleMinSpawnDistance = 15f;

        [Header("Decorations Settings")]
        public GameObject[] decorPrefabs;
        public float decorXOffset = 6f;
        public float decorMinSpacing = 8f;
        public float decorMaxSpacing = 15f;
        public float decorChancePerPlatform = 1f;
        public int decorPoolSize = 40;
        public float decorHeightOffset = 4f;

        [Header("Car Decorations (side cars)")]
        public GameObject carPrefab;
        public GameObject[] carPrefabs;
        public float carXOffset = 9f;
        public float carMinSpacing = 10f;
        public float carMaxSpacing = 18f;
        public float carChancePerPlatform = 0.8f;
        public int carPoolSize = 40;

        // Налаштування парковки (варіації)
        [Tooltip("Максимальне випадкове поздовжнє зміщення парковки (вперед/назад по Z)")]
        public float carMaxZJitter = 0.6f;
        [Tooltip("Максимальне випадкове бокове зміщення (X) — щоб машини не всі в точці")]
        public float carMaxXJitter = 0.5f;
        [Tooltip("Максимальна випадкова ротація навколо Y (градуси) для парковки")]
        public float carMaxYRotationJitter = 10f;

        [Header("Sidewalk (pavement) Settings")]
        public GameObject sidewalkPrefab;
        public float sidewalkXOffset = 3.0f;
        public float sidewalkWidth = 2.0f;
        public int sidewalkPoolSize = 40;
        public float sidewalkHeightOffset;

        [Header("Slow-time Pickup (bonus)")]
        public GameObject slowTimePrefab;
        public float slowTimeChance = 0.08f;
        public float slowTimeMinDistanceFromEdge = 1f;
        public float slowTimeMinSpawnDistance = 6f;
        public float slowTimeDuration = 5f;

        [Tooltip("На скільки швидко зменшується шанс появи бонуса (од. шанс/хвилина).")]
        public float slowTimeDecreasePerMinute = 0.02f;

        [Tooltip("Мінімальний шанс появи бонуса (не опускається нижче).")]
        public float minSlowTimeChance = 0.1f;

        private class DoubleObstacleInfo { public float edgeStart; public float edgeEnd; public float startCenterZ; }
        private readonly List<DoubleObstacleInfo> _activeDoubleObstacles = new List<DoubleObstacleInfo>();

        [Header("Objects Pool")]
        public int poolSize = 20;

        private readonly Queue<GameObject> _platformQueue = new Queue<GameObject>();
        private readonly List<GameObject> _platformPool = new List<GameObject>();
        private readonly List<GameObject> _decorPool = new List<GameObject>();
        private readonly List<GameObject> _sidewalkPool = new List<GameObject>();
        private readonly List<GameObject> _carPool = new List<GameObject>();
        private float _nextSpawnZ;

        private float _initialObstacleChance;
        private float _initialDoubleObstacleChance;
        private float _elapsedTime;
        private float _initialSlideObstacleChance;
        private float _initialSlowTimeChance;

        private void Start()
        {
            var position1 = player.position;
            _platformHeight = position1.y - heightOffset;
            _nextSpawnZ = position1.z;
            InitializePool();
            InitializeDecorPool();
            InitializeSidewalkPool();
            SpawnInitialPlatforms();
            InitializeCarPool();

            _initialObstacleChance = obstacleChance;
            _initialDoubleObstacleChance = doubleObstacleChance;
            _initialSlideObstacleChance = slideObstacleChance;
            _initialSlowTimeChance = slowTimeChance;
            _elapsedTime = 0f;
        }

        private void Update()
        {
            _elapsedTime += Time.deltaTime;

            float singleIncreasePerSecond = obstacleChanceIncreasePerMinute / 60f;
            float doubleIncreasePerSecond = doubleObstacleChanceIncreasePerMinute / 60f;
            float slideIncreasePerSecond = slideObstacleChanceIncreasePerMinute / 60f;

            float newSingle = _initialObstacleChance + singleIncreasePerSecond * _elapsedTime;
            float newDouble = _initialDoubleObstacleChance + doubleIncreasePerSecond * _elapsedTime;
            float newSlide = _initialSlideObstacleChance + slideIncreasePerSecond * _elapsedTime;

            obstacleChance = Mathf.Min(obstacleChanceMax, newSingle);
            doubleObstacleChance = Mathf.Min(obstacleChanceMax, newDouble);
            slideObstacleChance = Mathf.Min(obstacleChanceMax, newSlide);

            float slowDecreasePerSecond = slowTimeDecreasePerMinute / 60f;
            float newSlow = _initialSlowTimeChance - slowDecreasePerSecond * _elapsedTime;
            slowTimeChance = Mathf.Max(minSlowTimeChance, newSlow);

            if (player.position.z + (platformLength * (platformsAhead - 1)) > _nextSpawnZ)
            {
                SpawnPlatform();
            }

            if (_platformQueue.Count <= 0) return;
            var oldestPlatform = _platformQueue.Peek();
            if (oldestPlatform.transform.position.z + recycleDistance < player.position.z)
            {
                RecyclePlatform();
            }
        }

        private void InitializePool()
        {
            for (var i = 0; i < poolSize; i++)
            {
                var platform = Instantiate(platformPrefabs[0]);
                platform.SetActive(false);
                _platformPool.Add(platform);
            }
        }

        private void InitializeDecorPool()
        {
            if (decorPrefabs == null || decorPrefabs.Length == 0) return;

            for (int i = 0; i < decorPoolSize; i++)
            {
                var prefab = decorPrefabs[Random.Range(0, decorPrefabs.Length)];
                if (prefab == null) continue;

                var decor = Instantiate(prefab);
                decor.SetActive(false);
                _decorPool.Add(decor);
            }
        }

        private void InitializeCarPool()
        {
            if ((carPrefabs == null || carPrefabs.Length == 0) && carPrefab == null) return;

            for (int i = 0; i < carPoolSize; i++)
            {
                GameObject prefab = null;
                if (carPrefabs != null && carPrefabs.Length > 0)
                    prefab = carPrefabs[Random.Range(0, carPrefabs.Length)];
                else
                    prefab = carPrefab;

                if (prefab == null) continue;

                var c = Instantiate(prefab);
                c.SetActive(false);
                _carPool.Add(c);
            }
        }

        private GameObject GetCarFromPool()
        {
            if (_carPool.Count > 0)
            {
                var c = _carPool[0];
                _carPool.RemoveAt(0);
                return c;
            }

            GameObject prefab = null;
            if (carPrefabs != null && carPrefabs.Length > 0)
                prefab = carPrefabs[Random.Range(0, carPrefabs.Length)];
            else
                prefab = carPrefab;

            return prefab == null ? null : Instantiate(prefab);
        }

        private void InitializeSidewalkPool()
        {
            for (int i = 0; i < sidewalkPoolSize; i++)
            {
                if (sidewalkPrefab == null) break;
                var s = Instantiate(sidewalkPrefab);
                s.SetActive(false);
                _sidewalkPool.Add(s);
            }
        }

        private void SpawnInitialPlatforms()
        {
            for (var i = 0; i < platformsAhead; i++)
            {
                SpawnPlatform();
            }
        }

        private void SpawnPlatform()
        {
            var platform = GetPlatformFromPool();
            if (platform == null) return;

            platform.transform.position = new Vector3(0, _platformHeight, _nextSpawnZ);
            platform.SetActive(true);
            SpawnSidewalksOnPlatform(platform);
            SpawnDecorationsOnPlatform(platform);
            SpawnCarsOnPlatform(platform);

            float platformCenterZ = platform.transform.position.z;

            bool coveredByLong = false;
            foreach (var info in _activeDoubleObstacles)
            {
                if (!(platformCenterZ >= info.edgeStart) || !(platformCenterZ <= info.edgeEnd)) continue;
                coveredByLong = true;
                break;
            }

            if (!coveredByLong)
            {
                List<GameObject> obstacles = new List<GameObject>();

                if (obstacleDoubleJumpPrefab != null && Random.value < doubleObstacleChance)
                {
                    GameObject longObstacle = SpawnDoubleJumpObstacle(platform);
                    if (longObstacle != null) obstacles.Add(longObstacle);
                }
                else
                {
                    GameObject slideObstacle = SpawnObstacleSlide(platform, obstacles);
                    if (slideObstacle != null) obstacles.Add(slideObstacle);

                    GameObject singleObstacle = SpawnObstacleSingleJump(platform, obstacles);
                    if (singleObstacle != null) obstacles.Add(singleObstacle);
                }

                SpawnCoinsOnPlatform(platform, obstacles);
                SpawnSlowTimeOnPlatform(platform);
            }

            _platformQueue.Enqueue(platform);
            _nextSpawnZ += platformLength;
        }

        private void RecyclePlatform()
        {
            GameObject platform = _platformQueue.Dequeue();

            float platformCenterZ = platform.transform.position.z;
            for (int i = _activeDoubleObstacles.Count - 1; i >= 0; i--)
            {
                if (Mathf.Approximately(_activeDoubleObstacles[i].startCenterZ, platformCenterZ))
                {
                    _activeDoubleObstacles.RemoveAt(i);
                }
            }

            foreach (Transform child in platform.transform)
            {
                Destroy(child.gameObject);
            }

            platform.SetActive(false);
            _platformPool.Add(platform);
        }

        private void SpawnCoinsOnPlatform(GameObject platform, List<GameObject> obstacles)
        {
            if (coinPrefab == null) return;

            var position = platform.transform.position;
            float platformStartZ = position.z - platformLength / 2;
            float platformEndZ = position.z + platformLength / 2;

            float availableLength = platformLength - (2 * coinMinDistanceFromEdge);
            float startZ = platformStartZ + coinMinDistanceFromEdge;

            int maxPossibleCoins = Mathf.FloorToInt(availableLength / coinSpacing);
            int coinCount = Mathf.Min(Random.Range(1, maxCoinsPerPlatform + 1), maxPossibleCoins);

            List<Vector3> safeCoinPositions = new List<Vector3>();

            for (int i = 0; i < coinCount; i++)
            {
                Vector3 coinPos = new Vector3(
                    0,
                    platform.transform.position.y + coinHeight,
                    startZ + i * coinSpacing
                );

                if (coinPos.z > platformEndZ - coinMinDistanceFromEdge)
                    break;

                bool tooCloseToObstacle = false;
                
                foreach (var obstacle in obstacles)
                {
                    if (obstacle == null || !IsTooCloseToObstacle(coinPos, obstacle)) continue;
                    tooCloseToObstacle = true;
                    break;
                }

                if (!tooCloseToObstacle)
                {
                    foreach (var longObstacleInfo in _activeDoubleObstacles)
                    {
                        if (!(coinPos.z >= longObstacleInfo.edgeStart - coinMinDistanceFromObstacle) ||
                            !(coinPos.z <= longObstacleInfo.edgeEnd + coinMinDistanceFromObstacle)) continue;
                        tooCloseToObstacle = true;
                        break;
                    }
                }

                if (!tooCloseToObstacle)
                {
                    float platformCenterZ = platform.transform.position.z;
                    foreach (var longObstacleInfo in _activeDoubleObstacles)
                    {
                        if (!(platformCenterZ >= longObstacleInfo.edgeStart) ||
                            !(platformCenterZ <= longObstacleInfo.edgeEnd)) continue;
                        tooCloseToObstacle = true;
                        break;
                    }
                }

                if (!tooCloseToObstacle)
                {
                    safeCoinPositions.Add(coinPos);
                }
            }

            if (safeCoinPositions.Count < Mathf.Max(1, coinCount / 2))
            {
                safeCoinPositions.AddRange(FindAlternativeCoinPositions(platform, obstacles, coinCount - safeCoinPositions.Count));
            }

            foreach (var coinPos in safeCoinPositions)
            {
                GameObject coin = Instantiate(coinPrefab, coinPos, Quaternion.identity);
                coin.transform.parent = platform.transform;
                coin.SetActive(true);
            }
        }

        private bool IsTooCloseToObstacle(Vector3 coinPos, GameObject obstacle)
        {
            if (obstacle == null) return false;

            Renderer obstacleRenderer = obstacle.GetComponent<Renderer>();
            if (obstacleRenderer != null)
            {
                Bounds obstacleBounds = obstacleRenderer.bounds;

                obstacleBounds.Expand(coinMinDistanceFromObstacle);

                return obstacleBounds.Contains(coinPos);
            }
            else
            {
                float obstacleZ = obstacle.transform.position.z;
                float obstacleHalfLength = GetObstacleLength(obstacle) / 2f;

                float minSafeZ = obstacleZ - obstacleHalfLength - coinMinDistanceFromObstacle;
                float maxSafeZ = obstacleZ + obstacleHalfLength + coinMinDistanceFromObstacle;

                return coinPos.z >= minSafeZ && coinPos.z <= maxSafeZ;
            }
        }

        private float GetObstacleLength(GameObject obstacle)
        {
            Renderer renderer = obstacle.GetComponent<Renderer>();
            if (renderer != null)
            {
                return renderer.bounds.size.z;
            }

            if (obstacle.name.ToLower().Contains("double") || obstacle.name.ToLower().Contains("long"))
            {
                return longObstacleLength;
            }

            return 1f;
        }

        private List<Vector3> FindAlternativeCoinPositions(GameObject platform, List<GameObject> obstacles, int desiredCount)
        {
            List<Vector3> positions = new List<Vector3>();
            var position = platform.transform.position;
            float platformStartZ = position.z - platformLength / 2;
            float platformEndZ = position.z + platformLength / 2;

            int attempts = 0;
            int maxAttempts = desiredCount * 5; // Збільшено кількість спроб

            while (positions.Count < desiredCount && attempts < maxAttempts)
            {
                attempts++;

                float z = Random.Range(platformStartZ + coinMinDistanceFromEdge, platformEndZ - coinMinDistanceFromEdge);
                Vector3 candidatePos = new Vector3(0, platform.transform.position.y + coinHeight, z);

                bool isSafe = true;

                // Перевіряємо звичайні перешкоди
                foreach (var obstacle in obstacles)
                {
                    if (obstacle == null || !IsTooCloseToObstacle(candidatePos, obstacle)) continue;
                    isSafe = false;
                    break;
                }

                if (isSafe)
                {
                    foreach (var longObstacleInfo in _activeDoubleObstacles)
                    {
                        if (!(candidatePos.z >= longObstacleInfo.edgeStart - coinMinDistanceFromObstacle) ||
                            !(candidatePos.z <= longObstacleInfo.edgeEnd + coinMinDistanceFromObstacle)) continue;
                        isSafe = false;
                        break;
                    }
                }

                if (isSafe)
                {
                    float platformCenterZ = platform.transform.position.z;
                    foreach (var longObstacleInfo in _activeDoubleObstacles)
                    {
                        if (!(platformCenterZ >= longObstacleInfo.edgeStart) ||
                            !(platformCenterZ <= longObstacleInfo.edgeEnd)) continue;
                        isSafe = false;
                        break;
                    }
                }

                if (!isSafe) continue;
                bool tooCloseToOtherCoins = false;
                foreach (var existingPos in positions)
                {
                    if (!(Mathf.Abs(candidatePos.z - existingPos.z) < coinSpacing * 0.8f)) continue;
                    tooCloseToOtherCoins = true;
                    break;
                }

                if (!tooCloseToOtherCoins)
                {
                    positions.Add(candidatePos);
                }
            }

            return positions;
        }

        private bool IsPlatformCoveredByLongObstacle(GameObject platform)
        {
            float platformCenterZ = platform.transform.position.z;
            float platformStartZ = platformCenterZ - platformLength / 2;
            float platformEndZ = platformCenterZ + platformLength / 2;

            foreach (var longObstacleInfo in _activeDoubleObstacles)
            {
                if (!(platformEndZ < longObstacleInfo.edgeStart || platformStartZ > longObstacleInfo.edgeEnd))
                {
                    return true;
                }
            }
            return false;
        }

        private void SpawnSlowTimeOnPlatform(GameObject platform)
        {
            if (slowTimePrefab == null) return;
            if (Random.value > slowTimeChance) return;

            var position = platform.transform.position;
            float platformStartZ = position.z - platformLength / 2f;
            float platformEndZ = position.z + platformLength / 2f;

            List<float> coinZPositions = GetChildPositions(platform, "coin");
            List<float> obstacleZPositions = GetChildPositions(platform, "obstacle");

            float chosenZ = float.NaN;
            for (int attempt = 0; attempt < 12; attempt++)
            {
                float z = Random.Range(platformStartZ + slowTimeMinDistanceFromEdge, platformEndZ - slowTimeMinDistanceFromEdge);

                if (z < player.position.z + slowTimeMinSpawnDistance) continue;

                // Перевіряємо, чи не знаходиться пікап всередині довгої перешкоди
                bool insideLong = false;
                foreach (var info in _activeDoubleObstacles)
                {
                    if (!(z >= info.edgeStart) || !(z <= info.edgeEnd)) continue;
                    insideLong = true; break;
                }
                if (insideLong) continue;

                // Перевірка колізій з монетами
                bool tooCloseToCoin = false;
                foreach (float coinZ in coinZPositions)
                {
                    if (!(Mathf.Abs(z - coinZ) < coinSpacing * 0.8f)) continue;
                    tooCloseToCoin = true;
                    break;
                }
                if (tooCloseToCoin) continue;

                bool tooCloseToObstacle = false;
                foreach (float obstacleZ in obstacleZPositions)
                {
                    if (!(Mathf.Abs(z - obstacleZ) < 1.5f)) continue;
                    tooCloseToObstacle = true;
                    break;
                }
                if (tooCloseToObstacle) continue;

                chosenZ = z;
                break;
            }

            if (float.IsNaN(chosenZ)) return;

            float y = platform.transform.position.y + coinHeight;

            Vector3 pos = new Vector3(0f, y, chosenZ);
            GameObject pickup = Instantiate(slowTimePrefab, pos, Quaternion.identity);
            pickup.transform.parent = platform.transform;
            var comp = pickup.GetComponent<SlowTimePickup>();
            if (comp != null) comp.duration = slowTimeDuration;
            pickup.SetActive(true);
        }

        private void SpawnCarsOnPlatform(GameObject platform)
        {
            if ((carPrefabs == null || carPrefabs.Length == 0) && carPrefab == null) return;
            if (Random.value > carChancePerPlatform) return;

            var position = platform.transform.position;
            float platformStartZ = position.z - platformLength / 2f;
            float platformEndZ = position.z + platformLength / 2f;

            float z = platformStartZ + Random.Range(0f, carMinSpacing);

            while (z < platformEndZ)
            {
                float step = Random.Range(carMinSpacing, carMaxSpacing);

                GameObject carL = GetCarFromPool();
                if (carL != null)
                {
                    float zJitter = Random.Range(-carMaxZJitter, carMaxZJitter);
                    float xJitter = Random.Range(-carMaxXJitter, carMaxXJitter);

                    Vector3 posL = new Vector3(-carXOffset + xJitter, platform.transform.position.y, z + zJitter);
                    carL.transform.position = posL;

                    float baseYaw = 0f;
                    float yawJitter = Random.Range(-carMaxYRotationJitter, carMaxYRotationJitter);
                    carL.transform.rotation = Quaternion.Euler(0f, baseYaw + yawJitter, 0f);

                    carL.transform.parent = platform.transform;
                    carL.SetActive(true);
                }

                GameObject carR = GetCarFromPool();
                if (carR != null)
                {
                    float zJitter = Random.Range(-carMaxZJitter, carMaxZJitter);
                    float xJitter = Random.Range(-carMaxXJitter, carMaxXJitter);

                    Vector3 posR = new Vector3(carXOffset + xJitter, platform.transform.position.y, z + zJitter);
                    carR.transform.position = posR;

                    float baseYawR = 0f;
                    float yawJitterR = Random.Range(-carMaxYRotationJitter, carMaxYRotationJitter);
                    carR.transform.rotation = Quaternion.Euler(0f, baseYawR + yawJitterR, 0f);

                    carR.transform.parent = platform.transform;
                    carR.SetActive(true);
                }

                z += step;
            }
        }

        private void SpawnDecorationsOnPlatform(GameObject platform)
        {
            if (decorPrefabs == null) return;
            if (Random.value > decorChancePerPlatform) return;

            var position = platform.transform.position;
            float platformStartZ = position.z - platformLength / 2f;
            float platformEndZ = position.z + platformLength / 2f;

            float gridStep = 1f;

            float z = platformStartZ + Random.Range(0f, decorMinSpacing);
            
            Quaternion leftRot = Quaternion.Euler(0f, 90f, 0f);
            Quaternion rightRot = Quaternion.Euler(0f, -90f, 0f);

            while (z < platformEndZ)
            {
                float step = Random.Range(decorMinSpacing, decorMaxSpacing);

                float snappedZ = Mathf.Round(z / gridStep) * gridStep;

                GameObject decorL = GetDecorFromPool();
                if (decorL != null)
                {
                    Vector3 posL = new Vector3(-decorXOffset, platform.transform.position.y + decorHeightOffset, snappedZ);
                    decorL.transform.position = posL;
                    decorL.transform.rotation = leftRot;
                    decorL.transform.parent = platform.transform;
                    decorL.SetActive(true);
                }

                GameObject decorR = GetDecorFromPool();
                if (decorR != null)
                {
                    Vector3 posR = new Vector3(decorXOffset, platform.transform.position.y + decorHeightOffset, snappedZ);
                    decorR.transform.position = posR;
                    decorR.transform.rotation = rightRot;
                    decorR.transform.parent = platform.transform;
                    decorR.SetActive(true);
                }

                z += step;
            }
        }

        private void SpawnSidewalksOnPlatform(GameObject platform)
        {
            if (sidewalkPrefab == null) return;

            float centerZ = platform.transform.position.z;
            float length = platformLength;

            GameObject left = GetSidewalkFromPool();
            if (left != null)
            {
                float y = platform.transform.position.y + sidewalkHeightOffset;
                Vector3 posL = new Vector3(-sidewalkXOffset, y, centerZ);
                left.transform.position = posL;
                Vector3 s = left.transform.localScale;
                s.z = length;
                s.x = sidewalkWidth;
                left.transform.localScale = s;
                left.transform.parent = platform.transform;
                left.SetActive(true);
            }

            GameObject right = GetSidewalkFromPool();
            if (right == null) return;
            {
                float y = platform.transform.position.y + sidewalkHeightOffset;
                Vector3 posR = new Vector3(sidewalkXOffset, y, centerZ);
                right.transform.position = posR;
                Vector3 s = right.transform.localScale;
                s.z = length;
                s.x = sidewalkWidth;
                right.transform.localScale = s;
                right.transform.parent = platform.transform;
                right.SetActive(true);
            }
        }

        private GameObject SpawnObstacleSingleJump(GameObject platform, List<GameObject> existingObstacles)
        {
            if (obstacleSingleJumpPrefab == null) return null;
            if (Random.value > obstacleChance) return null;

            var position = platform.transform.position;
            float platformStartZ = position.z - platformLength / 2;
            float platformEndZ = position.z + platformLength / 2;

            List<float> coinZPositions = GetChildPositions(platform, "coin");
            List<float> existingObstaclesZ = GetChildPositions(platform, "obstacle");
            existingObstaclesZ.AddRange(GetZPositionsFromObstacles(existingObstacles));

            float requiredMinDistance = Mathf.Max(obstacleMinDistanceFromObstacle, slideObstacleMinDistanceFromObstacle);

            float chosenZ = float.NaN;

            for (int attempt = 0; attempt < obstaclePlacementAttempts; attempt++)
            {
                float z = Random.Range(platformStartZ + obstacleMinDistanceFromEdge, platformEndZ - obstacleMinDistanceFromEdge);

                if (z < player.position.z + obstacleMinSpawnDistance) continue;

                // перевірка відстані до монет
                if (!IsPositionSafeFromObjects(z, coinZPositions, obstacleMinDistanceFromCoin)) continue;

                if (!IsPositionSafeFromObjects(z, existingObstaclesZ, requiredMinDistance)) continue;

                bool insideLong = false;
                foreach (var info in _activeDoubleObstacles)
                {
                    if (!(z >= info.edgeStart - requiredMinDistance) ||
                        !(z <= info.edgeEnd + requiredMinDistance)) continue;
                    insideLong = true; break;
                }
                if (insideLong) continue;

                bool tooCloseBeforeSlide = false;
                if (existingObstacles != null)
                {
                    foreach (var ex in existingObstacles)
                    {
                        if (ex == null) continue;
                        string n = ex.name.ToLower();
                        if (!n.Contains("slide")) continue;
                        float slideZ = ex.transform.position.z;
                        float delta = slideZ - z;
                        if (!(delta > 0f) || !(delta < slideRequiredClearanceBefore)) continue;
                        tooCloseBeforeSlide = true;
                        break;
                    }
                }
                if (tooCloseBeforeSlide) continue;

                bool tooCloseToSlide = false;
                if (existingObstacles != null)
                {
                    foreach (var ex in existingObstacles)
                    {
                        if (ex == null) continue;
                        string n = ex.name.ToLower();
                        if (!n.Contains("slide")) continue;
                        float slideZ = ex.transform.position.z;
                        float delta = Mathf.Abs(slideZ - z);
                        if (!(delta < minDistanceBetweenSingleAndSlide)) continue;
                        tooCloseToSlide = true;
                        break;
                    }
                }
                if (tooCloseToSlide) continue;

                chosenZ = z;
                break;
            }

            if (float.IsNaN(chosenZ)) return null;

            Vector3 obstaclePos = new Vector3(0, platform.transform.position.y + obstacleHeightOffset, chosenZ);

            GameObject obstacle = Instantiate(obstacleSingleJumpPrefab, obstaclePos, Quaternion.identity);
            obstacle.transform.parent = platform.transform;
            obstacle.SetActive(true);

            return obstacle;
        }
        
        private GameObject SpawnObstacleSlide(GameObject platform, List<GameObject> existingObstacles)
        {
            if (obstacleSlidePrefab == null) return null;
            if (Random.value > slideObstacleChance) return null;

            var position = platform.transform.position;
            float platformStartZ = position.z - platformLength / 2;
            float platformEndZ = position.z + platformLength / 2;

            List<float> coinZPositions = GetChildPositions(platform, "coin");
            List<float> existingObstaclesZ = GetChildPositions(platform, "obstacle");
            existingObstaclesZ.AddRange(GetZPositionsFromObstacles(existingObstacles));

            float chosenZ = float.NaN;
            for (int attempt = 0; attempt < slideObstaclePlacementAttempts; attempt++)
            {
                float z = Random.Range(platformStartZ + slideObstacleMinDistanceFromEdge, platformEndZ - slideObstacleMinDistanceFromEdge);

                if (z < player.position.z + obstacleMinSpawnDistance) continue;

                // відстань до монет
                bool collidesCoin = !IsPositionSafeFromObjects(z, coinZPositions, slideObstacleMinDistanceFromCoin);
                if (collidesCoin) continue;

                // відстань до інших перешкод
                bool collidesObs = !IsPositionSafeFromObjects(z, existingObstaclesZ, slideObstacleMinDistanceFromObstacle);
                if (collidesObs) continue;

                // перевірка довгих перешкод
                bool insideLong = false;
                foreach (var info in _activeDoubleObstacles)
                {
                    if (!(z >= info.edgeStart - slideObstacleMinDistanceFromObstacle) ||
                        !(z <= info.edgeEnd + slideObstacleMinDistanceFromObstacle)) continue;
                    insideLong = true; break;
                }
                if (insideLong) continue;

                bool tooCloseToSingle = false;
                if (existingObstacles != null)
                {
                    foreach (var ex in existingObstacles)
                    {
                        if (ex == null) continue;
                        string n = ex.name.ToLower();
                        if (n.Contains("slide") || !n.Contains("obstacle")) continue;
                        float singleZ = ex.transform.position.z;
                        float delta = Mathf.Abs(singleZ - z);
                        if (!(delta < minDistanceBetweenSingleAndSlide)) continue;
                        tooCloseToSingle = true;
                        break;
                    }
                }
                if (tooCloseToSingle) continue;

                chosenZ = z;
                break;
            }

            if (float.IsNaN(chosenZ)) return null;

            Vector3 obstaclePos = new Vector3(0f, platform.transform.position.y + slideObstacleHeightOffset, chosenZ);

            GameObject obstacle = Instantiate(obstacleSlidePrefab, obstaclePos, Quaternion.identity);
            obstacle.transform.parent = platform.transform;
            obstacle.SetActive(true);
            return obstacle;
        }

        private GameObject SpawnDoubleJumpObstacle(GameObject platform)
        {
            if (obstacleDoubleJumpPrefab == null) return null;

            float startCenterZ = platform.transform.position.z;
            float edgeStart = startCenterZ - longObstacleLength / 2f;
            float edgeEnd = startCenterZ + longObstacleLength / 2f;

            if (edgeStart < player.position.z + longObstacleMinSpawnDistance)
            {
                return null;
            }

            foreach (var info in _activeDoubleObstacles)
            {
                if (!(edgeEnd < info.edgeStart || edgeStart > info.edgeEnd))
                    return null;
            }

            Vector3 pos = new Vector3(0, platform.transform.position.y + doubleObstacleHeightOffset, startCenterZ);

            GameObject obstacle = Instantiate(obstacleDoubleJumpPrefab, pos, Quaternion.identity);

            Vector3 scale = obstacle.transform.localScale;
            scale.z = longObstacleLength;
            obstacle.transform.localScale = scale;

            obstacle.transform.parent = platform.transform;
            obstacle.SetActive(true);

            _activeDoubleObstacles.Add(new DoubleObstacleInfo
            {
                edgeStart = edgeStart,
                edgeEnd = edgeEnd,
                startCenterZ = startCenterZ
            });

            SpawnCoinsOnLongObstacle(obstacle, edgeStart, edgeEnd);
            return obstacle;
        }

        private void SpawnCoinsOnLongObstacle(GameObject obstacle, float edgeStart, float edgeEnd)
        {
            if (coinPrefab == null) return;

            Renderer obstacleRenderer = obstacle.GetComponent<Renderer>();
            float obstacleTopY = obstacle.transform.position.y;

            if (obstacleRenderer != null)
            {
                obstacleTopY = obstacleRenderer.bounds.max.y;
            }
            else
            {
                obstacleTopY = obstacle.transform.position.y + (obstacle.transform.localScale.y / 2f);
            }

            obstacleTopY += longObstacleCoinHeight;

            float startZ = edgeStart + coinMinDistanceFromEdge;
            float endZ = edgeEnd - coinMinDistanceFromEdge;

            if (endZ <= startZ) return;

            int maxPossibleCoins = Mathf.FloorToInt((endZ - startZ) / coinSpacing);
            int coinCount = Mathf.Clamp(maxPossibleCoins, 3, 8);

            for (int i = 0; i < coinCount; i++)
            {
                float progress = (float)i / (coinCount - 1);
                float z = Mathf.Lerp(startZ, endZ, progress);

                Vector3 coinPos = new Vector3(0, obstacleTopY, z);

                GameObject coin = Instantiate(coinPrefab, coinPos, Quaternion.identity);
                coin.transform.parent = obstacle.transform.parent;
                coin.SetActive(true);
            }
        }

        private List<float> GetChildPositions(GameObject platform, string nameFilter)
        {
            List<float> positions = new List<float>();
            foreach (Transform child in platform.transform)
            {
                if (child.name.ToLower().Contains(nameFilter))
                {
                    positions.Add(child.position.z);
                }
            }
            return positions;
        }

        private List<float> GetZPositionsFromObstacles(List<GameObject> obstacles)
        {
            var list = new List<float>();
            if (obstacles == null) return list;
            foreach (var o in obstacles)
            {
                if (o == null) continue;
                list.Add(o.transform.position.z);
            }
            return list;
        }

        private float FindSafeObstaclePosition(float platformStartZ, float platformEndZ,
            List<float> coinZPositions, List<float> existingObstaclesZ)
        {
            float chosenZ = float.NaN;

            for (int attempt = 0; attempt < obstaclePlacementAttempts; attempt++)
            {
                float obstacleZ = Random.Range(
                    platformStartZ + obstacleMinDistanceFromEdge,
                    platformEndZ - obstacleMinDistanceFromEdge
                );

                if (obstacleZ < player.position.z + obstacleMinSpawnDistance)
                    continue;

                if (!IsPositionSafeFromObjects(obstacleZ, coinZPositions, obstacleMinDistanceFromCoin))
                    continue;

                if (!IsPositionSafeFromObjects(obstacleZ, existingObstaclesZ, obstacleMinDistanceFromObstacle))
                    continue;

                chosenZ = obstacleZ;
                break;
            }

            return chosenZ;
        }

        private bool IsPositionSafeFromObjects(float checkZ, List<float> objectZPositions, float minDistance)
        {
            return objectZPositions.All(objectZ => !(Mathf.Abs(checkZ - objectZ) < minDistance));
        }

        private GameObject GetSidewalkFromPool()
        {
            if (_sidewalkPool.Count <= 0) return sidewalkPrefab == null ? null : Instantiate(sidewalkPrefab);
            var s = _sidewalkPool[0];
            _sidewalkPool.RemoveAt(0);
            return s;
        }

        private GameObject GetPlatformFromPool()
        {
            if (_platformPool.Count > 0)
            {
                var platform = _platformPool[0];
                _platformPool.RemoveAt(0);
                return platform;
            }

            var newPlatform = Instantiate(platformPrefabs[0]);
            return newPlatform;
        }

        private GameObject GetDecorFromPool()
        {
            if (_decorPool.Count > 0)
            {
                var d = _decorPool[0];
                _decorPool.RemoveAt(0);
                return d;
            }

            if (decorPrefabs == null || decorPrefabs.Length == 0) return null;
            
            var prefab = decorPrefabs[Random.Range(0, decorPrefabs.Length)];
            if (prefab == null) return null;
            var newDecor = Instantiate(prefab);
            return newDecor;
        }
    }
}