using UnityEngine;

public class EnemyHpBar : MonoBehaviour
{
    [SerializeField] private EnemyStatus status;
    [SerializeField] private Transform fillRoot;

    void OnEnable()
    {
        status.OnHpChanged += UpdateBar;
    }

    void OnDisable()
    {
        status.OnHpChanged -= UpdateBar;
    }



    void UpdateBar(int hp, int maxHp)
    {
        float rate = (float)hp / maxHp;
        fillRoot.localScale = new Vector3(rate, fillRoot.localScale.y, fillRoot.localScale.z);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
