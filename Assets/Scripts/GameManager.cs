using UnityEngine;
using Fusion;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;

// Kế thừa IPlayerJoined để tự động nhận sự kiện khi có người vào phòng
public class GameManager : SimulationBehaviour, IPlayerJoined
{
    public static GameManager Instance { get; private set; }

    [Header("Settings")]
    [SerializeField] private NetworkObject playerPrefab;
    [SerializeField] private Transform[] spawnPoints;

    [Header("Cinemachine")]
    public CinemachineCamera playerCam;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    // Sự kiện của Fusion 2
    public void PlayerJoined(PlayerRef player)
    {
        // Trong Shared Mode, mỗi máy tự spawn cho chính mình (LocalPlayer)
        if (player == Runner.LocalPlayer)
        {
            StartCoroutine(WaitToSpawn(player));
        }
    }

    IEnumerator WaitToSpawn(PlayerRef player)
    {
        // Đợi 1 frame để dữ liệu mạng ổn định
        yield return null;

        Transform spawnTransform = GetSpawnPoint(player);
        Vector3 spawnPos = spawnTransform.position;
        Quaternion spawnRot = spawnTransform.rotation;

        Debug.Log($"Đang spawn Player tại vị trí: {spawnPos}");

        // Lệnh Spawn kèm theo Callback để thiết lập Camera ngay lập tức
        Runner.Spawn(
            playerPrefab,
            spawnPos,
            spawnRot,
            player,
            (runner, obj) =>
            {
                // Sau khi Object được tạo ra, gán Camera ngay
                SetupCamera(obj.transform);
            });
    }

    private void SetupCamera(Transform target)
    {
        if (playerCam != null)
        {
            playerCam.Follow = target;
            playerCam.LookAt = target;
            Debug.Log("Camera đã bám theo nhân vật mới!");
        }
    }

    private Transform GetSpawnPoint(PlayerRef player)
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("Không có SpawnPoints, dùng vị trí mặc định (0,5,0)");
            return transform; // Trả về chính GameManager nếu không có điểm spawn
        }

        var players = Runner.ActivePlayers.ToList();
        // Sắp xếp để mọi máy đều có chung thứ tự danh sách
        players.Sort((a, b) => a.RawEncoded.CompareTo(b.RawEncoded));

        int index = players.IndexOf(player);
        if (index < 0) index = 0;

        // Tránh lỗi vượt quá số lượng mảng SpawnPoints
        index = index % spawnPoints.Length;

        return spawnPoints[index];
    }
}