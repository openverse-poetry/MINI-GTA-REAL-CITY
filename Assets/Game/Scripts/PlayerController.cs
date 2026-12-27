using UnityEngine;
namespace MiniGTA {
 [RequireComponent(typeof(CharacterController))]
 public class PlayerController:MonoBehaviour {
  public float walkSpeed=5,sprintSpeed=8,jumpHeight=1.3f,gravity=-22;public SurvivalNeeds needs;
  CharacterController cc;Vector3 velocity;public bool IsDriving;
  void Awake(){cc=GetComponent<CharacterController>();if(!needs)needs=GetComponent<SurvivalNeeds>();}
  void Update(){
   if(IsDriving||ZavrikGameApp.IsPaused||Cursor.lockState!=CursorLockMode.Locked)return;
   float x=Input.GetAxisRaw("Horizontal"),z=Input.GetAxisRaw("Vertical");Vector3 input=new Vector3(x,0,z).normalized;
   Camera cam=Camera.main;Vector3 f=cam?Vector3.ProjectOnPlane(cam.transform.forward,Vector3.up).normalized:Vector3.forward;Vector3 r=cam?Vector3.ProjectOnPlane(cam.transform.right,Vector3.up).normalized:Vector3.right;Vector3 move=f*input.z+r*input.x;
   float multiplier=needs?needs.MovementMultiplier:1f;float baseSpeed=Input.GetKey(KeyCode.LeftShift)?sprintSpeed:walkSpeed;
   cc.Move(move*(baseSpeed*multiplier)*Time.deltaTime);if(move.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(move),12*Time.deltaTime);
   if(cc.isGrounded&&velocity.y<0)velocity.y=-2;if(cc.isGrounded&&Input.GetKeyDown(KeyCode.Space)&&multiplier>.45f)velocity.y=Mathf.Sqrt(jumpHeight*-2*gravity);
   velocity.y+=gravity*Time.deltaTime;cc.Move(velocity*Time.deltaTime);
  }
 }
}