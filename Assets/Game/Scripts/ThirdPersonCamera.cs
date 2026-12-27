using UnityEngine;
namespace MiniGTA {
 public class ThirdPersonCamera : MonoBehaviour {
  public Transform target; public float sensitivity=3,smooth=12; float yaw,pitch=12;
  public void SetTarget(Transform next) { target=next; if(target) yaw=target.eulerAngles.y; }
  void LateUpdate() {
   if(!target)return;
   if(Cursor.lockState==CursorLockMode.Locked) {
    yaw+=Input.GetAxis("Mouse X")*sensitivity;
    pitch-=Input.GetAxis("Mouse Y")*sensitivity;
    pitch=Mathf.Clamp(pitch,-15,55);
   }
   Quaternion q=Quaternion.Euler(pitch,yaw,0);
   Vector3 wanted=target.position+q*new Vector3(0,3.2f,-6);
   transform.position=Vector3.Lerp(transform.position,wanted,smooth*Time.deltaTime);
   transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(target.position+Vector3.up*1.4f-transform.position),smooth*Time.deltaTime);
  }
 }
}