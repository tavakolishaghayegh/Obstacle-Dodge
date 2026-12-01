 using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] float MoveSpeed=2f;
    
    void Start()
    {
        
        
    }

    
    void Update()
    {
        MovePlayer();
    
        
    }
    void MovePlayer()
    {
        float xValue = Input.GetAxis("Horizontal")* Time.deltaTime* MoveSpeed;
        float yValue= 0.001f;
        float zValue= Input.GetAxis("Vertical")* Time.deltaTime* MoveSpeed;
   
        transform.Translate(xValue,yValue,zValue);
        
    }
}
