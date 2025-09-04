using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 按钮控制旋转 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //transform.Translate(new Vector3(0.1f, 0, 0));
        //transform.Rotate(new Vector3(0, 1, 0));
    }
    void OnGUI()
    {
        if (GUILayout.Button("左移动"))
        {
            this.transform.Translate(1, 0, 0);
        }
        if (GUILayout.Button("右移动"))
        {
            this.transform.Translate(new Vector3(-1, 0, 0));
        }
        if (GUILayout.Button("右旋转"))
        {
            this.transform.Rotate(new Vector3(0, 1, 0));
        }
        if (GUILayout.Button("左旋转"))
        {
            this.transform.Rotate(new Vector3(0, -1, 0));
        }
        if (GUILayout.Button("上移动"))
        {
            this.transform.Translate(new Vector3(0, 1, 0));
        }
        if (GUILayout.Button("下移动"))
        {
            this.transform.Translate(new Vector3(0, -1, 0));
        }
        if (GUILayout.Button("后移动"))
        {
            this.transform.Translate(new Vector3(0, 0, 1));
        }
        if (GUILayout.Button("前移动"))
        {
            this.transform.Translate(new Vector3(0, 0, -1));
        }
    }
}
