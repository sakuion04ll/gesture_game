using UnityEngine;

public class toriggerKari : MonoBehaviour
{
    public GameObject peaceOb;
    public GameObject fingerHeartOb;
    public GameObject pointingOb;
    public GameObject fisingOb;
    public GameObject banOb;
    public GameObject shakeOb;
    public GameObject effectObject;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.P)) // PeaceのP
        {
            Debug.Log("ピースポーズ検出（仮）！");
            TriggerPose(peaceOb);
            TriggerPose(effectObject);
        }

        if(Input.GetKeyDown(KeyCode.F)) 
        {
            Debug.Log("指ハート検出（仮）！");
            TriggerPose(fingerHeartOb);
            TriggerPose(effectObject);
        }

        if(Input.GetKeyDown(KeyCode.S)) 
        {
            Debug.Log("指差し検出（仮）！");
            TriggerPose(pointingOb);
            TriggerPose(effectObject);
        }

        if(Input.GetKeyDown(KeyCode.T)) 
        {
            Debug.Log("釣って検出（仮）！");
            TriggerPose(fisingOb);
            TriggerPose(effectObject);
        }

        if(Input.GetKeyDown(KeyCode.B)) 
        {
            Debug.Log("バーン検出（仮）！");
            TriggerPose(banOb);
            TriggerPose(effectObject);
        }

        if(Input.GetKeyDown(KeyCode.C)) 
        {
            Debug.Log("手振る検出（仮）！");
            TriggerPose(shakeOb);
            TriggerPose(effectObject);
        }

        
    }

    void TriggerPose(GameObject obj)
    {
        obj.SetActive(true); // SetActiveで起動
    }
}
