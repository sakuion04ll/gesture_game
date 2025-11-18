using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class effectOperation : MonoBehaviour
{
    public GameObject effectObject; // Effectオブジェクト

    void OnEnable()
    {
        StartCoroutine(StopEffectAfterDelay(2f)); // 2秒後に止める
    }

    private IEnumerator StopEffectAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        effectObject.SetActive(false);
    }
}


