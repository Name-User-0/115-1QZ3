using UnityEngine;

namespace QZ3
{
    public sealed class PlayerController : MonoBehaviour
    {
        public int score = 0;
        public int health = 3;

        private void OnTriggerEnter(Collider other)
        {
            GameObject target = other.gameObject;
            if (!target.activeInHierarchy)
            {
                return;
            }

            if (target.CompareTag("Coin"))
            {
                score += 10;
                Debug.Log("獲得金幣！");
                target.SetActive(false);
                Destroy(target);
            }
            else if (target.CompareTag("Enemy") && health > 0)
            {
                health -= 1;
                Debug.Log("被敵人擊中！剩餘血量：" + health);
                if (health == 0)
                {
                    Debug.Log("遊戲結束！");
                }
            }
            else if (target.CompareTag("HealthPack") && health > 0)
            {
                health += 1;
                Debug.Log("取得補包！剩餘血量：" + health);
                target.SetActive(false);
                Destroy(target);
            }
        }
    }
}
