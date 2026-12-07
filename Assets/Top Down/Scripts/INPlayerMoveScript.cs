using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class INPlayerMoveScript : MonoBehaviour
{
    public static INPlayerMoveScript Player;

    public Rigidbody2D RB;
    public float Speed = 5;
    public ProjectileController BulletPrefab;

    private void Awake()
    {
        Player = this;
    }

    void Update()
    {
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        Vector2 vel = Vector2.zero;
        if (Keyboard.current.dKey.isPressed)
        {
            vel.x = Speed;
            sr.flipX = false;
        }
        else if (Keyboard.current.aKey.isPressed)
        {
            vel.x = -Speed;
            sr.flipX = true;
        }
        RB.linearVelocity = vel;

        //If I click, shoot!
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            //Okay, but where am I aiming? Let's find out where the mouse cursor is
            Vector3 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            //This little bit of math calculates what direction the bullet should
            //  aim to be facing at the mouse cursor. Don't sweat the details
            float angle = Mathf.Atan2(pos.y - transform.position.y, pos.x - transform.position.x) * Mathf.Rad2Deg;
            //Spawn the projectile where the player is, and give it a Z-rotation of the above
            Instantiate(BulletPrefab, transform.position, Quaternion.Euler(0, 0, angle));
        }
    }

    // private void OnTriggerEnter2D(Collider2D other)
    // {
        //If I walk into the exit. . .
    //    if (other.gameObject.CompareTag("Exit"))
    //    {
            //Win the game!
   //         SceneManager.LoadScene("You Win");
    //    }
    //}

    //private void OnCollisionEnter2D(Collision2D other)
    //{
        //If I walk into a monster or other hazard. . .
    //    if (other.gameObject.CompareTag("Hazard"))
    //    {
            //Lose the game!
     //       SceneManager.LoadScene("You Lose");
     //   }
    //}
}
