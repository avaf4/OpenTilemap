using UnityEngine;

public class Spelmanite_movement : MonoBehaviour
{
    Animator animator;
    public float speed = 4f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // set the reference to the animator
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
            // when user presses S, the character walks forward
        if (Input.GetKeyDown(KeyCode.S) || Input.GetAxis("Vertical") < -0.5f)
        {
            transform.Translate(speed * Vector2.down * Time.deltaTime);
            animator.SetBool("walking_front", true);
        }
        else
        {
            animator.SetBool("walking_front", false);
        }
        // when user presses W, the character walks backwards
        if (Input.GetKeyDown(KeyCode.W) || Input.GetAxis("Vertical") > 0.5f)
        {
            transform.Translate(speed * Vector2.up * Time.deltaTime);
            animator.SetBool("walking_back", true);
        }
        else
        {
            animator.SetBool("walking_back", false);
        }
        // when user presses A, the character walks left
        if (Input.GetKeyDown(KeyCode.A) || Input.GetAxis("Horizontal") < -0.5f)
        {
            transform.Translate(speed * Vector2.left * Time.deltaTime);
            animator.SetBool("walking_left", true);
        }
        else
        {
            animator.SetBool("walking_left", false);
        }
        // when user presses D, the character walks right
        if (Input.GetKeyDown(KeyCode.D) || Input.GetAxis("Horizontal") > 0.5f)
        {
            transform.Translate(speed * Vector2.right * Time.deltaTime);
            animator.SetBool("walking_right", true);
        }
        else
        {
            animator.SetBool("walking_right", false);
        }
    }
}
