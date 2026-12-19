using System.Collections;
using System.Collections.Generic;
using System.Timers;
using UnityEngine;

public class PlayerRotate : MonoBehaviour
{
    private GameObject _object;
    public Matrix4x4 worldMatrix { get; set; }=new Matrix4x4();
    void Start()
    {
        worldMatrix = Matrix4x4.identity;
    }
    void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }
    // Update is called once per frame
    void Update()
    {
        Vector3 rad = new Vector3();
        if(Input.GetKeyDown(KeyCode.RightArrow))
        {
            rad.y = -2.0f;
            Debug.Log("‰E–îˆó‚ª‰Ÿ‚³‚ê‚½");
        }
        if(Input.GetKeyDown(KeyCode.LeftArrow))
        {
            rad.y = 2.0f;
            Debug.Log("¶–îˆó‚ª‰Ÿ‚³‚ê‚½");
        }
        if( Input.GetKeyDown(KeyCode.UpArrow))
        {
            rad.x = 2.0f;
            Debug.Log("ã–îˆó‚ª‰Ÿ‚³‚ê‚½");
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            rad.x = -2.0f;
            Debug.Log("‰º–îˆó‚ª‰Ÿ‚³‚ê‚½");
        }
        Matrix4x4 rotMatrix = Matrix4x4.Rotate(Quaternion.Euler(rad.x, rad.y, 0));




        worldMatrix=worldMatrix*(transMatrix*rotMatrix);
        transform.position = worldMatrix.GetColumn(3);
        transform.localScale = worldMatrix.lossyScale;

    }
}
