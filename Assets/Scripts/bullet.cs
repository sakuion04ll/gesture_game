using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bullet : MonoBehaviour
{
    private bool isDefeated = false;  // 一度倒れたかどうか
    [SerializeField] private Rigidbody rb;

    private void OnCollisionEnter(Collision collision)
    {
        if (isDefeated) return;  // すでに倒れていたら処理しない

        if (collision.gameObject.tag == this.gameObject.tag)
        {
            Debug.Log("当たった！団扇が倒れる！");
            isDefeated = true; // 一度だけ反応するようにする
            FallDown();
            FindObjectOfType<GameManager>().FanDefeated();
        }
    }
  

    private void FallDown()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.AddForce(Vector3.back * 300f);
        }

        Destroy(gameObject, 2f);
    }
}



