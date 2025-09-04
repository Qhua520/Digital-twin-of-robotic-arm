using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 总体旋转 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void dz_xuanzhuan_right()
    { 
       transform.Rotate(new Vector3(0,10,0));
    }
    public void dz_xuanzhuan_left()
    {
        transform.Rotate(new Vector3(0, -10, 0));
    }
    public void dabi_xuanzhuan_upward()
    {
        transform.Rotate(new Vector3(0, 10, 0));
    }
    public void dabi_xuanzhuan_downward()
    {
        transform.Rotate(new Vector3(0,-10,0));
    }
    public void zhuakou_jiaqu()
    {
        transform.Rotate(new Vector3(-10, 0, 0));
    }
    public void zhuakou_songkai()
    {
        transform.Rotate(new Vector3(10, 0, 0));
    }
    public void xiaozhuakou_jiaqu()
    {
        transform.Rotate(new Vector3(0, 0, 10));
    }
    public void xiaozhuakou_songkai()
    {
        transform.Rotate(new Vector3(0, 0, -10));
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
