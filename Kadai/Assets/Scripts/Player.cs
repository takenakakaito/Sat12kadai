using UnityEngine;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    public GameObject bulletPrefab;
    private float vertical = 0.0f;
    private float horizontal = 0.0f;

    private GameObject _object;
    public Matrix4x4 worldMatrix { get; set; } = new Matrix4x4();
    void Start()
    {
        worldMatrix = Matrix4x4.identity;
        vertical = 0.0f;
        horizontal = 0.0f;
    }
    void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.UpArrow))
        {
            vertical = -2.0f;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            vertical = 2.0f;
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            horizontal = -2.0f;
        }
        if(Input.GetKey(KeyCode.RightArrow))
        {
            horizontal = 2.0f;
        }
        var qHorizontal = Quaternion.AngleAxis(horizontal, Vector3.up);
        var qVertical = Quaternion.AngleAxis(vertical, Vector3.right);
        var q = qHorizontal * qVertical;

        // 回転行列を作成
        Matrix4x4 rotMatrix = Matrix4x4.Rotate(q);

        // 平行移動
        Vector3 vec = new Vector3();
        if (Input.GetKey(KeyCode.W))
        {
            vec.z = 0.5f;
        }
        if (Input.GetKey(KeyCode.S))
        {
            vec.z = -0.5f;
        }
        var p_q = new Quaternion(vec.x, vec.y, vec.z, 0);
        var q_asterisk = new Quaternion(-q.x, -q.y, -q.z, q.w);
        var q_dash = q * p_q * q_asterisk;

        Vector3 moveVec = new Vector3(q_dash.x, q_dash.y, q_dash.z);

        // 現在の座標に、回転後の移動ベクトルを足して平行移動行列を作る
        Vector3 currentPos = worldMatrix.GetColumn(3);
        Matrix4x4 transMatrix = Matrix4x4.Translate(currentPos + moveVec);

        // ゲーム空間上の行列を更新する
        worldMatrix = transMatrix * rotMatrix;

        // ゲーム空間上の行列から座標、回転、拡大縮小を取得して設定する
        transform.position = worldMatrix.GetColumn(3);
        transform.rotation = worldMatrix.rotation;
        transform.localScale = worldMatrix.lossyScale;
        // オブジェクトをプレイヤーに追従させる
        if (Input.GetKeyUp(KeyCode.Z))
        {
            if (_object == null && bulletPrefab != null)
            {
                _object = Instantiate(bulletPrefab);
            }

            if (_object != null)
            {
                Vector4 offset = new Vector4(0, 0, 2, 0);
                // 位置関係も考慮する為、同次座標系にする
                offset.w = 1;

                // プレイヤーから見て Z ＋方向に 2 離れた位置にオブジェクトを配置する
                var playerToObject = worldMatrix * offset;
                _object.transform.position = playerToObject;
            }
        }
    }
}
