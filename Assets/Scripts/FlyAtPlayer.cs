using UnityEngine;

public class FlyAtPlayer : MonoBehaviour
{
    [SerializeField] float flyspeed=0.1f;
    [SerializeField] Transform player;
    Vector3 playerPosition;
   
    void Start()
    {
        playerPosition=player.transform.position;
       
        
    }

    
    void Update()
    {
        MoveToPlay();
        
        DestroyWhenReached();
        
    }
    void MoveToPlay()
    {
        transform.position=Vector3.MoveTowards(transform.position,playerPosition,Time.deltaTime*flyspeed);
        
    }
    void DestroyWhenReached()
    {
        if (transform.position==playerPosition)
        {
            Destroy(gameObject);
            
        }
        
    }
}
