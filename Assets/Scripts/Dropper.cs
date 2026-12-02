using UnityEngine;

public class Dropper : MonoBehaviour
{
  [SerializeField] float  timeTowait=2f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time > timeTowait)
        {
            Debug.Log("Lookout Below!");
            
        }
        
    }
}
