using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem.Editor;

public class PlayerManager : MonoBehaviour
{
    //移動ベクトル
    private Vector3 _vector =new Vector3(0.0f,0.0f, 0.0f);
    //移動量
    private const float _scalar = 0.1f;

   

    private void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }

   
    // Update is called once per frame
    void Update()
    {
        //移動ベクトル
        _vector.z = 0;
        //wを押すと前進
        if(Input.GetKey(KeyCode.W))
        {
            _vector.z = _scalar;
        }
        //sを押すと後退
        if (Input.GetKey(KeyCode.S))
        {
            _vector.z = -_scalar;
        }
        //現在の座標
        var pos = transform.position;
        //座標にベクトルを＋
        pos.z += _vector.z;
        //座標を更新
        transform.position = pos;

       
    }
}
