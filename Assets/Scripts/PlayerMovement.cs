using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed;

    private Rigidbody2D body;
    private Animator anim;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        UpdateAnimator();
    }

    private void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");

        body.linearVelocity = new Vector2(
            horizontalInput * speed,
            body.linearVelocity.y
        );

        if (horizontalInput > 0.01f)
        {
            transform.localScale = Vector3.one;
        }
        else if (horizontalInput < -0.01f)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        if (Input.GetKey(KeyCode.Space))
        {
            body.linearVelocity = new Vector2(
                body.linearVelocity.x,
                speed / 2
            );
        }

        if (anim != null)
        {
            bool isRunning = Mathf.Abs(horizontalInput) > 0.01f;

            anim.SetBool("run", isRunning);

            Debug.Log("Animator: " + anim.name +
                    " | Run: " + isRunning);
        }
    }

    public void UpdateAnimator()
{
    anim = GetComponentInChildren<Animator>();

    if (anim == null)
    {
        Debug.LogError("Animator não encontrado!");
    }
}
}