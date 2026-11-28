

using UnityEngine;
using UnityEngine.InputSystem;

public class Grapple : MonoBehaviour
{
    public bool Holding;
    RaycastHit Hit;

    [Header("For Checking")]
    [SerializeField] private Grab_Weapon Weapon;


    [Header("UnFixed Variables")]
[SerializeField] private float Force;



    [Header("On Spawn")]
    [SerializeField] private GameObject Grabable;
    private SpringJoint Joint;
    
    private GameObject TempGame;

    [Header("Fixed Variables")]
    [SerializeField] private Rigidbody rig;
    
    [SerializeField] float MaxLinear;

    [Header("Head And String Visuals")]
    [SerializeField] private Transform FrameParent;
    [SerializeField] private Transform Head;
    [SerializeField] private float normalValue;
    [SerializeField] private Transform StartingPoint;
    [SerializeField] private Vector3 Direction;
    [SerializeField] private float forceAMT;
    [SerializeField] private float SpehreCastDistance;
    public bool isPulling;
    void Update()
    {
        if (Hit.normal != null)
        {
           // Debug.Log(Hit.normal);
        }


        if (Weapon.CheckType("Grapple"))
        {
        SendRaycast();
        OnContact();
        OnRelease();

        }
        
        
            
     


    }



    private void SendRaycast()
    {

 if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            
            Vector3 pos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(pos);
           if ( Physics.Raycast(ray, out Hit, 100f, LayerMask.GetMask("Ground")))
            {
SpawnCube();
                Holding = true;
               Vector3 Directiosn = Hit.point - Head.position;

                Head.rotation = Quaternion.LookRotation(Directiosn, Vector3.up);


            }


        }
    }


    private void OnContact()
    {
 //If It is a grappable surface (Plays Repeaditly while Holding)

      if (Holding && Hit.collider != null)
        {

            Head.SetParent(null);

            
          

            


            if (Physics.CheckSphere(Hit.point, SpehreCastDistance, LayerMask.GetMask("Grapple")))
            {
                isPulling = true;
               Head.GetComponent<Rigidbody>().linearVelocity = new Vector3(0, 0, 0);
            Joint = TempGame.GetComponent<SpringJoint>();
           Joint.connectedBody = rig;
            
            rig.maxLinearVelocity = MaxLinear;  
            }
            else
            {
                isPulling = false;
                SetHead();
            }
            
         
                

         
           

            


            

        }
    }

    private void OnRelease()
    {
 if (Holding && !Mouse.current.leftButton.isPressed)
        {
            isPulling = false;
            ResetHead();
            
          
            Holding = false;
            Destroy(TempGame.gameObject);
            TempGame = null;
Head.localPosition = new Vector3(-0.0299999993f, -8.77000046f, 4.8499999f);
           


        }
    }

    private void SpawnCube()
    {
        TempGame = Instantiate(Grabable);
        TempGame.transform.position = Hit.point;

    }

    private void SetHead()
    {
       
        
        Vector3 direction = Head.position - Hit.point;

        Head.GetComponent<Rigidbody>().isKinematic = false;
        Head.GetComponent<Rigidbody>().useGravity = false;
        Head.GetComponent<Rigidbody>().AddForce(Head.forward * forceAMT, ForceMode.Acceleration);
        Head.GetComponent<Rigidbody>().linearVelocity = new Vector3(0, 0, 0);

    }


    private void ResetHead()
    {

        Head.GetComponent<Rigidbody>().isKinematic = true;
        Head.GetComponent<Rigidbody>().useGravity = false;
        Head.transform.position = FrameParent.position;
        Head.SetParent(FrameParent);
        Head.localPosition = new Vector3(-0.0299999993f, -8.77000046f, 4.8499999f);

    }

    private void OnDrawGizmos()
    {
        
    }
}
