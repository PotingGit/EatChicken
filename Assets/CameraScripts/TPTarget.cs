using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TPTarget : MonoBehaviour
{
    public Transform target;
    public Transform refTarget;
    public Vector3 vLastForward = Vector3.zero;

    /*
    參數	                一般值	     God View
    M Vertical Limit Down	30	        85 （接近垂直往下看）
    M Vertical Limit Up	    60	        0 （不需要往上看）
    */
    private float mVerticalDegree;
    
    public float mVerticalLimitUp;
    public float mVerticalLimitDown;


    //開放給QuantumDebugInput System做旋轉 private -> public
    private Vector3 mHorizontalVector;
    public float mMouseRotateSensitivity = 60.0f;

    private bool _initialized = false;
    public Transform lookTarget;
    // Start is called before the first frame update
    void Start()
    {
        // 如果一開始就有目標，就直接初始化
        if (refTarget != null) 
        {
            InitializeCameraTarget(refTarget);
        }
    }



    // Update is called once per frame
    void Update()
    {
        if (refTarget == null) return;

        // 如果目標來了，但還沒初始化，就執行初始化
        if (!_initialized)
        {
            InitializeCameraTarget(refTarget);
        }

        target.position = refTarget.position;

        float fMX = Input.GetAxis("Mouse X");
        float fMY = Input.GetAxis("Mouse Y");
       // Debug.Log(fMX);

        mHorizontalVector = Quaternion.AngleAxis(fMX * mMouseRotateSensitivity*Time.deltaTime, Vector3.up) * mHorizontalVector;


        if (lookTarget != null)
        {
            mHorizontalVector = lookTarget.position - target.position;
            mHorizontalVector.y = 0.0f;
            mHorizontalVector.Normalize();
        }

        Vector3 rotationAxis = Vector3.Cross(mHorizontalVector, Vector3.up);
        mVerticalDegree += fMY * mMouseRotateSensitivity * Time.deltaTime;
        if (mVerticalDegree < -mVerticalLimitUp)
        {
            mVerticalDegree = -mVerticalLimitUp;
        }
        else if (mVerticalDegree > mVerticalLimitDown)
        {
            mVerticalDegree = mVerticalLimitDown;
        }
        Vector3 vFinalDir = Quaternion.AngleAxis(mVerticalDegree, rotationAxis) * mHorizontalVector;
        vFinalDir.Normalize();

        Quaternion qRot = Quaternion.LookRotation(vFinalDir);
        target.rotation = Quaternion.RotateTowards(target.rotation, qRot, 500 * Time.deltaTime);
       // transform.rotation = Quaternion.Lerp(transform.rotation, qRot, );

        //vLastForward = target.forward;
        //target.forward = vFinalDir;
    }

    private void OnDrawGizmos()
    {
        if(target != null) 
            Gizmos.DrawLine(target.position, target.position + target.forward*2.0f);
        if(lookTarget != null)
        {
            Gizmos.DrawWireSphere(lookTarget.position, 0.1f);
        }
    }

    public void InitializeCameraTarget(Transform targetSource)
    {
        target.position = targetSource.position;
        target.forward = targetSource.forward;
        
        Vector3 vDir = target.forward;
        vLastForward = vDir;
        
        mHorizontalVector = vDir;
        mHorizontalVector.y = 0.0f;
        mHorizontalVector.Normalize();
        
        _initialized = true;
    }
}
