using TMPro;
using UnityEngine;

public class FloatingDamageText : MonoBehaviour
{
    [SerializeField] private TMP_Text damageText;

    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float destroyTime = 1f;

    private void Start()
    {
        Destroy(gameObject, destroyTime);
    }

    private void Update()
    {
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;
    }

    public void SetDamage(int damage)
    {
        damageText.text = "-" + damage.ToString();
    }
}