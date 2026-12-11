using UnityEngine;

public class cookie : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision){
        if(collision.collider.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
