using System.Collections;
using UnityEngine;

public class firing : MonoBehaviour
{
    public GameObject mainOB;         // 弾
    public Transform spawnPoint;      // 発射位置
    public float shootForce = 500f;

    private Vector3 initialPosition;
    private Quaternion initialRotation;

    public float resetDelay = 2f;     // 元に戻すまでの時間

    void Start()
    {
        // 初期位置と回転を保存
        initialPosition = mainOB.transform.position;
        initialRotation = mainOB.transform.rotation;
    }

    void OnEnable()
    {
        // Rigidbody で発射
        Rigidbody rb = mainOB.GetComponent<Rigidbody>();
        rb.WakeUp(); 

        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.useGravity = false;
            rb.AddForce(spawnPoint.forward * shootForce, ForceMode.Impulse);
        }

        // 一定時間後にリセットする
        StartCoroutine(ResetMainOB());
    }

    private IEnumerator ResetMainOB()
    {
        yield return new WaitForSeconds(resetDelay);

        // 位置と回転を戻す
        mainOB.transform.position = initialPosition;
        mainOB.transform.rotation = initialRotation;


        // 非アクティブ化（再発射に備える）
        mainOB.SetActive(false);
    }
}
