using Fusion;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : NetworkBehaviour
{
    public Slider healthSlider;
    [SerializeField] private float maxHealth = 100f;

    [Networked]
    [OnChangedRender(nameof(UpdateUI))]
    public float CurrentHealth { get; set; }

    public override void Spawned()
    {
        // Chỉ máy chủ thiết lập máu ban đầu
        if (HasStateAuthority) CurrentHealth = maxHealth;
        UpdateUI();
    }

    public override void FixedUpdateNetwork()
    {
        // Chỉ máy khách có quyền điều khiển mới gửi lệnh bấm phím
        if (HasInputAuthority)
        {
            if (Input.GetKeyDown(KeyCode.M)) RPC_ChangeHealth(-10f); // Trừ 10 máu
            if (Input.GetKeyDown(KeyCode.N)) RPC_ChangeHealth(10f);  // Cộng 10 máu
        }
    }

    [Rpc(RpcSources.InputAuthority, RpcTargets.StateAuthority)]
    public void RPC_ChangeHealth(float amount)
    {
        // Logic thay đổi máu thực tế diễn ra trên Server
        CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 0, maxHealth);
    }

    // Cập nhật Slider UI khi CurrentHealth thay đổi
    void UpdateUI()
    {
        if (healthSlider != null)
        {
            healthSlider.value = CurrentHealth / maxHealth;
        }
    }
}
