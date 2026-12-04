using UnityEngine;

public class FlyAtPlayer : MonoBehaviour
{
    [SerializeField] float flyspeed=5;
    [SerializeField] Transform player;
    Vector3 playerPosition;
   
    void Start()
    {
        gameObject.SetActive(false);
        playerPosition=player.transform.position;
       
        
    }

    
    void Update()
    {
        MoveToPlay();
        
        DestroyWhenReached();
        
    }
    void MoveToPlay()
    {
        playerPosition=player.position;
        transform.position=Vector3.MoveTowards(transform.position,playerPosition,Time.deltaTime*flyspeed);
        
    }
    void DestroyWhenReached()
    {
        if (transform.position==playerPosition)
        {
            gameObject.SetActive(false);
            
        }
        
    }
}
