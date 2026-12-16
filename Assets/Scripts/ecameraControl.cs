using UnityEngine;

public class cameraControl : MonoBehaviour
{
    [SerializeField]private float speed;
    private float currentPox;
    private Vector3 velocity = Vector3.zero;

    private void Update(){
        currentPox = transform.position.x;
        float targetPox = GameObject.Find("Player").transform.position.x;
        if (currentPox != targetPox){
            Vector3 targetPosition = new Vector3(targetPox, transform.position.y, transform.position.z);
            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, speed * Time.deltaTime);
        }
    }
}
