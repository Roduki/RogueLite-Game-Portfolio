using UnityEngine;
using UnityEngine.InputSystem;

public class ItemPickup : MonoBehaviour
{
    [SerializeField] private GameObject promptUI;

    private WeaponData weapon;
    private Inventory playerInventory;

    public void Setup(WeaponData weaponData)
    {
        weapon = weaponData;
    }

    void Awake()
    {
        promptUI.SetActive(false);
    }

    void Update()
    {
        // 近くにプレイヤーがいなければ何もしない
        if (playerInventory == null) return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            // インベントリに入ったら、床から消える
            if (playerInventory.Add(weapon))
            {
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("インベントリがいっぱいです");
            }
        }
    }

    // 何かが拾える範囲に入ったとき
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) return; // アイテムの当たり判定は無視

        Inventory inv = other.GetComponentInParent<Inventory>();
        if (inv != null)
        {
            playerInventory = inv;

            //　UIの表示
            promptUI.SetActive(true);
        }
    }

    // 何かが拾える範囲から出たとき
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.isTrigger) return;

        Inventory inv = other.GetComponentInParent<Inventory>();
        if (inv != null)
        {
            playerInventory = null;

            // UIの非表示
            promptUI.SetActive(false);
        }
    }
}
