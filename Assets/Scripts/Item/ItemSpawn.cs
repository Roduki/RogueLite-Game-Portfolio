using UnityEngine;

public class ItemSpawn : MonoBehaviour
{
    [SerializeField] private GameObject itemPrefab; // スポーンするアイテムのプレハブ
    [SerializeField] private WeaponData weaponData; //　生成するアイテム


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnItem();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    // アイテムを生成
    void SpawnItem()
    {
        //prefabを生成
        GameObject item =Instantiate(itemPrefab, transform.position, Quaternion.identity);
        // 生成したアイテムの見た目を設定
        SpriteRenderer itemImage = item.GetComponentInChildren<SpriteRenderer>();
        itemImage.sprite = weaponData.sprite;

        // 生成したアイテムの情報を設定
        item.GetComponent<ItemPickup>().Setup(weaponData);
    }
}
